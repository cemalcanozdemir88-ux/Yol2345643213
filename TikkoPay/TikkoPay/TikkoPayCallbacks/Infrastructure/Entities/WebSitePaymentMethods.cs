namespace TikkoPayCallbacks.Infrastructure.Entities
{
    public class WebSitePaymentMethods
    {
        public Guid Id { get; set; }
        public Guid WebSiteleriId { get; set; }
        public int PaymentMethodId { get; set; }
        private string _ApiClientId;
        public string ApiClientId { get => _ApiClientId; set => _ApiClientId = TikkoPayCallbacks.Infrastructure.Helpers.SecretCrypto.Decrypt(value); }
        private string _ApiClientSecret;
        public string ApiClientSecret { get => _ApiClientSecret; set => _ApiClientSecret = TikkoPayCallbacks.Infrastructure.Helpers.SecretCrypto.Decrypt(value); }
        public string DepositCallbackUrl { get; set; }
        public string WithdrawCallbackUrl { get; set; }
        public int Type { get; set; }
        public DateTime KayitTarihi { get; set; }
        public Guid? KaydedenKullaniciId { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
