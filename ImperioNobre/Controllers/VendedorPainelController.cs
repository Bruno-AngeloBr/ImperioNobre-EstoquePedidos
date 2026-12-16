using Google.Apis.Sheets.v4;
using ImperioNobre.Models;
using ImperioNobre.Models.ViewModels;
using ImperioNobre.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ImperioNobre.Controllers
{
    public class VendedorPainelController : Controller
    {
        private readonly GoogleSheetsService _sheetsService;

        public VendedorPainelController(GoogleSheetsService sheetsService)
        {
            _sheetsService = sheetsService;
        }

        public IActionResult Index()
        {
            string nomeVendedor = HttpContext.Session.GetString("NomeUsuario");

            string tipoUsuario = HttpContext.Session.GetString("TipoUsuario");

            List<Produto> produtos = new List<Produto>();

            if (tipoUsuario == "Admin")
            {
                produtos = _sheetsService.LerEstoqueVendedor1("Produtos");
            }
            else
            {
                produtos = _sheetsService.LerEstoqueVendedor2("Produtos");
            }

            var dados = new PainelPrincipalVendedorViewModel
            {
                NomeVendedor = nomeVendedor,
                EstoqueVendedor = produtos
            };

            return View(dados);
        }

        public IActionResult Pedidos()
        {
            var listaAbas = _sheetsService.ListarAbas();

            var listaRemessas = _sheetsService.ListarRemessas(listaAbas);

            return View(listaRemessas);
        }

        // Action usada pela view Pedidos para listar itens
        [HttpGet]
        public IActionResult BuscarItensRemessa(string numeroRemessa)
        {
            var itens = _sheetsService.ListarItensDaRemessa(numeroRemessa);

            return Json(itens);
        }

        public IActionResult AddPedido()
        {
            var tipoUsuario = HttpContext.Session.GetString("TipoUsuario");

            List<Produto> produtos = new List<Produto>();

            if (tipoUsuario == "Admin")
            {
                produtos = _sheetsService.LerEstoqueVendedor1("Produtos");
            }
            else
            {
                produtos = _sheetsService.LerEstoqueVendedor2("Produtos");
            }

            var clientes = _sheetsService.LerClientes("Clientes");

            var vm = new AddPedidoViewModel
            {
                TipoUsuario = tipoUsuario,
                Produtos = produtos,
                Clientes = clientes
            };

            return View(vm);
        }
        
        [HttpPost]
        public IActionResult SalvarItensPedido([FromBody] SalvarPedidoViewModel dados)
        {
            try
            {
                if (dados == null)
                    return BadRequest("Os dados da remessa não foram informados.");

                if (dados.ItensPedido == null || !dados.ItensPedido.Any())
                    return BadRequest("A remessa precisa conter pelo menos um item.");

                string nomeAba = $"RM{dados.NumeroRemessa}";

                if (!_sheetsService.ExisteAba(nomeAba))
                {
                    return BadRequest($"A aba '{nomeAba}' não existe. O salvamento não foi realizado.");
                }

                // Recupera o nome do vendedor pela Session
                string nomeVendedor = HttpContext.Session.GetString("NomeUsuario");

                if (string.IsNullOrEmpty(nomeVendedor))
                    return Unauthorized("Sessão do vendedor não encontrada.");

                // Busca o cliente pelo ID
                var clientes = _sheetsService.LerClientes("Clientes");

                var cliente = clientes.FirstOrDefault(c => c.ClientID == dados.ClientId);

                if (cliente == null)
                    return BadRequest("Cliente não encontrado.");

                // Identifica a primeira linha disponível
                int linhaDestino = _sheetsService.ObterProximaLinhaRemessa(nomeAba);

                // Busca os produtos do vendedor
                List<Produto> produtos;

                string tipoUsuario = HttpContext.Session.GetString("TipoUsuario");

                if (string.IsNullOrEmpty(tipoUsuario))
                    return Unauthorized("Sessão do usuário não encontrada.");

                if (tipoUsuario == "Admin")
                {
                    produtos = _sheetsService.LerEstoqueVendedor1("Produtos");
                }
                else
                {
                    produtos = _sheetsService.LerEstoqueVendedor2("Produtos");
                }

                // Agrupa produtos repetidos e soma as quantidades
                var quantidadesPorProduto = dados.ItensPedido
                    .GroupBy(item => item.ProdutoId)
                    .ToDictionary(
                        grupo => grupo.Key,
                        grupo => grupo.Sum(item => item.Quantidade)
                    );

                string intervaloEstoque = tipoUsuario == "Admin" ? "H:M" : "O:T";

                // Valida o estoque de todos os produtos
                foreach (var quantidade in quantidadesPorProduto)
                {
                    var produto = produtos.FirstOrDefault(
                        p => p.ProdutosID == quantidade.Key
                    );

                    if (produto == null)
                        return BadRequest($"Produto ID {quantidade.Key} não encontrado.");

                    if (quantidade.Value <= 0)
                        return BadRequest("A quantidade vendida deve ser maior que zero.");

                    if (quantidade.Value > produto.QtdDisponivel)
                        return BadRequest(
                            $"Estoque insuficiente para {produto.Nome}. " +
                            $"Disponível: {produto.QtdDisponivel}."
                        );
                }

                foreach (var item in dados.ItensPedido)
                {
                    // Localiza o produto pelo ID
                    var produto = produtos.FirstOrDefault(p => p.ProdutosID == item.ProdutoId);

                    if (produto == null)
                        return BadRequest($"Produto com ID {item.ProdutoId} não encontrado.");

                    // Grava a linha completa na planilha
                    _sheetsService.AdicionarItensRemessa(
                        nomeAba,
                        linhaDestino,
                        nomeVendedor,
                        cliente.ClientID,
                        cliente.Nome,
                        dados.DataEntrega,
                        dados.DataPagamento,
                        produto,
                        item.Quantidade,
                        item.Preco,
                        item.Desconto,
                        item.TotalItem
                    );

                    // Avança para a próxima linha
                    linhaDestino++;
                }

                // Desconta o estoque depois de gravar os itens
                foreach (var quantidade in quantidadesPorProduto)
                {
                    _sheetsService.BaixarEstoque(
                        "Produtos",
                        intervaloEstoque,
                        quantidade.Key,
                        quantidade.Value
                    );
                }

                return Ok("Remessa salva com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar alterações: " + ex.Message);
                Console.WriteLine("Detalhes: " + ex.StackTrace);

                return StatusCode(500, "Erro ao salvar alterações.");
            }
        }

        
    }
}
