namespace Transactions.Infrastructure
{
    public static class Constants
    {
        public static int TikkoPaymentMethodId = 1;

        // AZTEKBET: Ad Soyad'ı boş gelen yatırım istekleri kabul edilmez.
        public static readonly Guid AztekBetWebSiteId = new("5902389A-E47C-409D-86DB-D37E02A956C5");
    }
}
