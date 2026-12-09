namespace TikkoPayYonetici.Core.DTOs.CekimTalepleri
{
    public class MultiTedarikciYonlendirmeDto
    {
        public Guid CekimTalepleriId { get; set; }
        public List<TedarikciWithAmount> TedarikciWithAmount { get; set; } = new();
        public YonlendirmeEkranBilgisi? Ekran { get; set; }
    }

    // Sadece log için: kullanıcının ekranda ne gördüğü. İş kurallarında kullanılmaz.
    public class YonlendirmeEkranBilgisi
    {
        public string? TiklamaNo { get; set; }
        public string? EkrandaTedarikci { get; set; }
        public string? EkrandaYonlendirilmeTarihi { get; set; }
        public bool? UyariGosterildi { get; set; }
        public string? UyariAcilis { get; set; }
        public string? UyariOnay { get; set; }
        public string? ListeYuklenme { get; set; }
        public string? SatirTiklama { get; set; }
        public string? YonlendirTiklama { get; set; }
    }

    public class TedarikciWithAmount
    {
        public Guid TedarikciId { get; set; }
        public decimal Amount { get; set; }
    }
}
