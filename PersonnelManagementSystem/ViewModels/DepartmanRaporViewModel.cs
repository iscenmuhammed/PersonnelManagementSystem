namespace PersonnelManagementSystem.ViewModels
{
    public class DepartmanRaporViewModel
    {
        public string DepartmanAdi { get; set; } = string.Empty;
        public int ToplamPersonel { get; set; }
        public double OrtalamaYas { get; set; }
        public int AktifPersonel { get; set; }
        public int PasifPersonel { get; set; }
    }
}
