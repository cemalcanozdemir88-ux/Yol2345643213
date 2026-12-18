namespace NorthHavaleTransactions.Infrastructure.Dtos
{
    public class WebSitePaymentMethodsDto
    {
        public Guid Id { get; set; }
        public Guid WebSiteleriId { get; set; }
        public double YaririmKomisyonOrani { get; set; }
        public double CekimKomisyonOrani { get; set; }
        public decimal BakiyeLimitor { get; set; }
        public decimal MinYatirimTutari { get; set; }
        public decimal MinCekimTutari { get; set; }
        private string _ApiClientId;
        public string ApiClientId { get => _ApiClientId; set => _ApiClientId = NorthHavaleTransactions.Helpers.SecretCrypto.Decrypt(value); }
        private string _ApiClientSecret;
        public string ApiClientSecret { get => _ApiClientSecret; set => _ApiClientSecret = NorthHavaleTransactions.Helpers.SecretCrypto.Decrypt(value); }
    }
}
