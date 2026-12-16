namespace ImperioNobre.Models.ViewModels
{
    public class TotalRemessaPorPeriodo
    {
        public string NumeroRemessa { get; set; }
        public double TotalGeral { get; set; }
        public double TotalPorPeriodo { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }
    }
}
