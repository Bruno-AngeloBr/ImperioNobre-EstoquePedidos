using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using ImperioNobre.Models;
using System.Globalization;
using System.Linq;
using ImperioNobre.Models.ViewModels;

namespace ImperioNobre.Services
{
    public class GoogleSheetsService
    {
        private readonly SheetsService _service;
        private readonly string _spreadsheetId;

        public GoogleSheetsService(IConfiguration config)
        {
            _spreadsheetId = config["GoogleSheets:SpreadsheetId"];

            if (string.IsNullOrWhiteSpace(_spreadsheetId))
            {
                throw new InvalidOperationException(
                    "A configuração 'GoogleSheets:SpreadsheetId' não foi encontrada."
                );
            }

            GoogleCredential credential;

            // =========================================================
            // LOCAL
            // =========================================================
            // Se existir um caminho para o arquivo JSON, usa o arquivo.
            var credencialPath = config["GoogleSheets:CredentialPath"];

            if (!string.IsNullOrWhiteSpace(credencialPath))
            {
                credential = GoogleCredential.FromFile(credencialPath).CreateScoped(SheetsService.Scope.Spreadsheets);
            }
            else
            {
                // =====================================================
                // AZURE
                // =====================================================
                // No Azure, usa o JSON armazenado nas Variáveis de Ambiente.
                var credentialsJson = config["GoogleSheets:CredentialsJson"];

                if (string.IsNullOrWhiteSpace(credentialsJson))
                {
                    throw new InvalidOperationException(
                        "Nenhuma credencial do Google foi configurada. " +
                        "Configure 'GoogleSheets:CredentialPath' para execução local " +
                        "ou 'GoogleSheets:CredentialsJson' no Azure."
                    );
                }

                credential = GoogleCredential.FromJson(credentialsJson).CreateScoped(SheetsService.Scope.Spreadsheets);
            }

            // Cria o serviço do Google Sheets autenticado
            _service = new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "ImperioNobre",
            });
        }

        public List<Produto> LerEstoqueGeral(string aba)
        {
            // Define o intervalo de colunas que você quer ler
            var range = $"{aba}!A:F";

            var request = _service.Spreadsheets.Values.Get(
                _spreadsheetId,
                range
            );

            var response = request.Execute();
            var linhas = response.Values;

            var produtosGeral = new List<Produto>();

            if (linhas == null || linhas.Count <= 1)
            {
                return produtosGeral;
            }

            // Começa em 2 para ignorar o cabeçalho
            for (int i = 2; i < linhas.Count; i++)
            {
                var coluna = linhas[i];

                // Garante que existem as 6 colunas necessárias
                if (coluna.Count < 6)
                    continue;

                produtosGeral.Add(new Produto
                {
                    ProdutosID = int.Parse(coluna[0].ToString()),
                    Nome = coluna[1].ToString(),
                    Tamanho = int.Parse(coluna[2].ToString()),
                    Sabor = coluna[3].ToString(),
                    PrecoUnit = double.Parse(coluna[4].ToString()),
                    QtdDisponivel = int.Parse(coluna[5].ToString()),
                });
            }

            return produtosGeral;
        }

        public List<Produto> LerEstoqueVendedor1(string aba)
        {
            // Define o intervalo de colunas que você quer ler
            var range = $"{aba}!H:M";

            var request = _service.Spreadsheets.Values.Get(
                _spreadsheetId,
                range
            );

            var response = request.Execute();
            var linhas = response.Values;

            var produtosGeral = new List<Produto>();

            if (linhas == null || linhas.Count <= 1)
            {
                return produtosGeral;
            }

            // Começa em 2 para ignorar o cabeçalho
            for (int i = 2; i < linhas.Count; i++)
            {
                var coluna = linhas[i];

                // Garante que existem as 6 colunas necessárias
                if (coluna.Count < 6)
                    continue;

                produtosGeral.Add(new Produto
                {
                    ProdutosID = int.Parse(coluna[0].ToString()),
                    Nome = coluna[1].ToString(),
                    Tamanho = int.Parse(coluna[2].ToString()),
                    Sabor = coluna[3].ToString(),
                    PrecoUnit = double.Parse(coluna[4].ToString()),
                    QtdDisponivel = int.Parse(coluna[5].ToString()),
                });
            }

            return produtosGeral;
        }

        public List<Produto> LerEstoqueVendedor2(string aba)
        {
            // Define o intervalo de colunas que você quer ler
            var range = $"{aba}!O:T";

            var request = _service.Spreadsheets.Values.Get(
                _spreadsheetId,
                range
            );

            var response = request.Execute();
            var linhas = response.Values;

            var produtosGeral = new List<Produto>();

            if (linhas == null || linhas.Count <= 1)
            {
                return produtosGeral;
            }

            // Começa em 2 para ignorar o cabeçalho
            for (int i = 2; i < linhas.Count; i++)
            {
                var coluna = linhas[i];

                // Garante que existem as 6 colunas necessárias
                if (coluna.Count < 6)
                    continue;

                produtosGeral.Add(new Produto
                {
                    ProdutosID = int.Parse(coluna[0].ToString()),
                    Nome = coluna[1].ToString(),
                    Tamanho = int.Parse(coluna[2].ToString()),
                    Sabor = coluna[3].ToString(),
                    PrecoUnit = double.Parse(coluna[4].ToString()),
                    QtdDisponivel = int.Parse(coluna[5].ToString()),
                });
            }

            return produtosGeral;
        }

        // Ler tabela clientes
        public List<Cliente> LerClientes(string aba)
        {
            // Define o intervalo de colunas que você quer ler
            var range = $"{aba}!A:B";

            var request = _service.Spreadsheets.Values.Get(
                _spreadsheetId,
                range
            );

            var response = request.Execute();
            var linhas = response.Values;

            var clientesGeral = new List<Cliente>();

            if (linhas == null || linhas.Count <= 1)
            {
                return clientesGeral;
            }

            // Começa em 1 para ignorar o cabeçalho
            for (int i = 1; i < linhas.Count; i++)
            {
                var coluna = linhas[i];

                // Garante que existem as 6 colunas necessárias
                if (coluna.Count < 2)
                    continue;

                clientesGeral.Add(new Cliente
                {
                    ClientID = int.Parse(coluna[0].ToString()),
                    Nome = coluna[1].ToString(),
                });
            }

            return clientesGeral;
        }

        public void AtualizarQuantidade(string aba, int produtoId, int novaQtd, int numeroEstoque)
        {
            string range;

            if (numeroEstoque == 1)
            {
                range = $"{aba}!H:H";
            }
            else
            {
                range = $"{aba}!O:O";
            }

            var request = _service.Spreadsheets.Values.Get(
                _spreadsheetId,
                range
            );

            var response = request.Execute();
            var linhas = response.Values;

            if (linhas == null)
                return;

            // Começa em 2 para ignorar o cabeçalho
            for (int i = 2; i < linhas.Count; i++)
            {
                if (linhas[i].Count == 0)
                    continue;

                if (int.TryParse(
                    linhas[i][0]?.ToString(),
                    out int idPlanilha)
                    && idPlanilha == produtoId)
                {
                    // A planilha começa na linha 2.
                    // Como i começa em 2 após o cabeçalho,
                    // a linha real é i + 1.

                    string updateRange;

                    if (numeroEstoque == 1)
                    {
                        updateRange = $"{aba}!M{i + 1}";
                    }
                    else
                    {
                        updateRange = $"{aba}!T{i + 1}";
                    }

                    var valueRange = new ValueRange
                    {
                        Values = new List<IList<object>>
                        {
                            new List<object> { novaQtd }
                        }
                    };

                    var updateRequest =
                        _service.Spreadsheets.Values.Update(
                            valueRange,
                            _spreadsheetId,
                            updateRange
                        );

                    updateRequest.ValueInputOption =
                        SpreadsheetsResource.ValuesResource
                            .UpdateRequest.ValueInputOptionEnum.RAW;

                    updateRequest.Execute();

                    break;
                }
            }
        }

        public int ObterProximaLinhaRemessa(string aba)
        {
            var requestLeitura = _service.Spreadsheets.Values.Get(_spreadsheetId, $"{aba}!A:A");

            var response = requestLeitura.Execute();

            var linhas = response.Values;

            // Considera a primeira linha como cabeçalho
            int linhaDestino = (linhas?.Count ?? 0) + 1;

            return linhaDestino;
        }

        public void AdicionarItensRemessa(string aba, int linhaDestino, string nomeVendedor, int clienteId,
            string nomeCliente, DateTime dataEntrega, DateTime dataPagamento, Produto produto, int quantidade,
            double preco, double desconto, double totalItem)
        {
            var valores = new ValueRange
            {
                Values = new List<IList<object>>
                {
                    new List<object>
                    {
                        nomeVendedor,                       // A - Vendedor
                        clienteId,                          // B - ClienteID
                        nomeCliente,                        // C - Cliente
                        quantidade,                         // D - Quantidade
                        produto.Nome,                       // E - Produto
                        produto.Tamanho,                    // F - Tamanho
                        produto.Sabor,                     // G - Sabor
                        dataEntrega.ToString("dd/MM/yyyy"), // H - Data de entrega
                        preco,                              // I - Valor unitário
                        desconto,                           // J - Desconto
                        totalItem,                          // K - Total
                        "",                                 // L - Pagamento
                        dataPagamento.ToString("dd/MM/yyyy"),// M - Data de pagamento
                        "",                                 // N - Entrega
                        ""                                  // O - Observações
                    }
                }
            };

            var requisicao = _service.Spreadsheets.Values.Update(
                valores,
                _spreadsheetId,
                $"{aba}!A{linhaDestino}:O{linhaDestino}"
            );

            requisicao.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            requisicao.Execute();
        }

        public void BaixarEstoque(string aba, string intervalo, int produtoId, int quantidadeVendida)
        {
            var range = $"{aba}!{intervalo}";

            var request = _service.Spreadsheets.Values.Get(_spreadsheetId, range);

            var response = request.Execute();
            var linhas = response.Values;

            if (linhas == null)
                throw new Exception("Não foi possível localizar o estoque.");

            for (int i = 2; i < linhas.Count; i++)
            {
                var coluna = linhas[i];

                if (coluna.Count < 6)
                    continue;

                int id = int.Parse(coluna[0].ToString());

                if (id == produtoId)
                {
                    int estoqueAtual = int.Parse(coluna[5].ToString());

                    int novoEstoque = estoqueAtual - quantidadeVendida;

                    if (novoEstoque < 0)
                        throw new Exception("Estoque insuficiente.");

                    // Calcula a linha real da planilha
                    int linhaPlanilha = i + 1;

                    var valores = new ValueRange
                    {
                        Values = new List<IList<object>>
                {
                    new List<object> { novoEstoque }
                }
                    };

                    var atualizacao = _service.Spreadsheets.Values.Update(
                        valores,
                        _spreadsheetId,
                        $"{aba}!{intervalo.Split(':')[1][0]}{linhaPlanilha}"
                    );

                    atualizacao.ValueInputOption =
                        SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

                    atualizacao.Execute();

                    return;
                }
            }
            throw new Exception($"Produto ID {produtoId} não encontrado no estoque.");
        }

        public bool ExisteAba(string nomeAba)
        {
            var planilha = _service.Spreadsheets.Get(_spreadsheetId).Execute();

            return planilha.Sheets.Any(aba => aba.Properties.Title == nomeAba);
        }

        public List<string> ListarAbas()
        {
            // Solicitando dados da planilha
            var request = _service.Spreadsheets.Get(_spreadsheetId);

            var response = request.Execute();

            var abas = response.Sheets.Select(s => s.Properties.Title).ToList();

            return abas;
        }

        public List<string> ListarRemessas(List<string> listaAbas)
        {
            List<string> listaRemessas = new List<string>();

            foreach (var aba in listaAbas)
            {
                // StartWith verifica inicio da String
                if (aba.StartsWith("RM"))
                {
                    listaRemessas.Add(aba);
                }
            }

            return listaRemessas;
        }

        public List<ItemPedido> ListarItensDaRemessa(string numeroRemessa)
        {
            // numeroRemessa corresponde ao nome da Aba

            var range = $"{numeroRemessa}!A:P";

            var request = _service.Spreadsheets.Values.Get(_spreadsheetId, range);

            var response = request.Execute();

            var linhas = response.Values;

            var itensRemessa = new List<ItemPedido>();

            if (linhas == null || linhas.Count <= 1)
                return itensRemessa;

            // Começa no 1 para ignorar cabeçalho
            for ( int i = 1; i < linhas.Count; i++ )
            {
                // linhas -> Representa as linhas da tabela
                // i Número da linha na horizontal
                // j Número da coluna na vertical

                itensRemessa.Add(new ItemPedido
                {
                    Vendedor = linhas[i][0].ToString(),
                    ClientId = int.Parse(linhas[i][1].ToString()),
                    NomeCliente = linhas[i][2].ToString(),
                    Quantidade = int.Parse(linhas[i][3].ToString()),
                    NomeProduto = linhas[i][4].ToString(),
                    Tamanho = int.Parse(linhas[i][5].ToString()),
                    Sabor = linhas[i][6].ToString(),
                    DataEntrega = Convert.ToDateTime(linhas[i][7].ToString()),
                    Preco = double.Parse(linhas[i][8].ToString().Replace("R$", "").Trim(),CultureInfo.GetCultureInfo("pt-BR")),

                    // Ternário para o caso de não haver desconto
                    Desconto = linhas[i].Count > 9 && !string.IsNullOrEmpty(linhas[i][9].ToString()) ? double.Parse(linhas[i][9].ToString().Replace("R$", "").Trim(), CultureInfo.GetCultureInfo("pt-BR")) : 0,
                    
                    TotalItem = double.Parse(linhas[i][10].ToString().Replace("R$", "").Trim(), CultureInfo.GetCultureInfo("pt-BR")),

                    // Usando ternários para o caso de células vazias
                    DescricaoPagamento = linhas[i].Count > 11 && !string.IsNullOrEmpty(linhas[i][11].ToString()) ? linhas[i][11].ToString() : "",
                    DataPagamento = Convert.ToDateTime(linhas[i][12].ToString()),
                    DescricaoEntrega = linhas[i].Count > 13 && !string.IsNullOrEmpty(linhas[i][13].ToString()) ? linhas[i][13].ToString() : "",
                    Observacao = linhas[i].Count > 14 && !string.IsNullOrEmpty(linhas[i][14].ToString()) ? linhas[i][14].ToString() : "",
                    DescricaoOrigemDaVenda = linhas[i].Count > 15 && !string.IsNullOrEmpty(linhas[i][15].ToString()) ? linhas[i][15].ToString() : ""
                });
            }

            return itensRemessa;
        }

        public TotalRemessaPorPeriodo BuscarTotaisPorRemessa(string numeroRemessa, int? mes = null, int? ano = null)
        {
            // Buscar datas de entrega e totais
            var range = $"{numeroRemessa}!H:K";

            var request = _service.Spreadsheets.Values.Get(_spreadsheetId, range);

            var response = request.Execute();

            var linhas = response.Values;

            // Inicializar total
            double totalGeral = 0;
            double totalPorPeriodo = 0;

            if (linhas != null)
            {
                for (int i = 1; i < linhas.Count; i++)
                {
                    DateTime dataEntrega = Convert.ToDateTime(linhas[i][0]);

                    double totalItem = double.Parse(linhas[i][3].ToString());

                    // Somar total geral
                    totalGeral += totalItem;

                    // Verificar se existe filtro de período
                    if (mes.HasValue && ano.HasValue)
                    {
                        if (dataEntrega.Month == mes && dataEntrega.Year == ano)
                        {
                            totalPorPeriodo += totalItem;
                        }
                    }
                }
            }

            // Retornar resultados
            TotalRemessaPorPeriodo resultado = new TotalRemessaPorPeriodo
            {
                NumeroRemessa = numeroRemessa,
                TotalGeral = totalGeral,
                TotalPorPeriodo = totalPorPeriodo,
                Mes = mes ?? 0,
                Ano = ano ?? 0
            };

            return resultado;
        }
    }
}