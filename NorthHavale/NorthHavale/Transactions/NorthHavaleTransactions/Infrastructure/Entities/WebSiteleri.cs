namespace NorthHavaleTransactions.Infrastructure.Entities
{
    public partial class WebSiteleri
    {
        public Guid Id { get; set; }

        public string Baslik { get; set; }

        public string WebSiteUrl { get; set; }

        public double YaririmKomisyonOrani { get; set; }

        public double CekimKomisyonOrani { get; set; }

        public double OdemeKomisyonOrani { get; set; }

        private string _ApiClientId;
        public string ApiClientId { get => _ApiClientId; set => _ApiClientId = NorthHavaleTransactions.Helpers.SecretCrypto.Decrypt(value); }

        private string _ApiClientSecret;
        public string ApiClientSecret { get => _ApiClientSecret; set => _ApiClientSecret = NorthHavaleTransactions.Helpers.SecretCrypto.Decrypt(value); }

        public decimal MinYatirimTutari { get; set; }

        public bool SilindiMi { get; set; }

        public DateTime KayitTarihi { get; set; }

        public Guid? KaydedenKullaniciId { get; set; }

        public DateTime? GuncellemeTarihi { get; set; }

        public Guid? GuncelleyenKullaniciId { get; set; }

        public string DepositCallbackUrl { get; set; }

        public string WithdrawCallbackUrl { get; set; }

    }
}
