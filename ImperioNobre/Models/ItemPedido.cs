using ImperioNobre.Models;
using System.Globalization;

namespace ImperioNobre.Models
{
    public class ItemPedido
    {
        public string Vendedor { get; set; }
        public int ClientId { get; set; }
        public string NomeCliente { get; set; }
        public int Quantidade { get; set; }
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; }
        public int Tamanho { get; set; }
        public string Sabor { get; set; }
        public DateTime DataEntrega { get; set; }
        public double Preco { get; set; }
        public double Desconto { get; set; }
        public double TotalItem { get; set; }
        public string DescricaoPagamento { get; set; }
        public DateTime DataPagamento { get; set; }
        public string DescricaoEntrega { get; set; }
        public string Observacao { get; set; }
        public string DescricaoOrigemDaVenda { get; set; }
    }
}
