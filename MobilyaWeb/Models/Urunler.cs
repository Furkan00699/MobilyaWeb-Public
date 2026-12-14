namespace MobilyaWeb.Models
{
    public class Urunler
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; } = "";
        public string? ResimAdi { get; set; }
        public int Fiyat { get; set; }
        public int Stok { get; set; }
        
    }
}
