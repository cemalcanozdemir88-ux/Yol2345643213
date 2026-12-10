using System.Text.Json;

namespace TedarikciHizmet.Services.Concretes
{
    // Siteye giden onay/iptal bildirimlerinin istek ve cevap kaydı.
    // Dosya: <uygulama klasörü>/logs/site-bildirim/yyyy-MM-dd.txt (günde bir dosya, satır başına bir kayıt).
    // Log yazılamazsa bildirim akışı asla bozulmaz.
    internal static class SiteBildirimLogu
    {
        private static readonly object _kilit = new();

        public static void Yaz(string tur, string url, string istekGovdesi, int? httpKodu, string? cevap, long ms, string? hata)
        {
            try
            {
                var klasor = Path.Combine(AppContext.BaseDirectory, "logs", "site-bildirim");
                Directory.CreateDirectory(klasor);

                var satir = JsonSerializer.Serialize(new
                {
                    zaman = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    tur,
                    url,
                    istek = istekGovdesi,
                    http = httpKodu,
                    cevap,
                    ms,
                    hata
                });

                lock (_kilit)
                {
                    File.AppendAllText(Path.Combine(klasor, $"{DateTime.Now:yyyy-MM-dd}.txt"), satir + Environment.NewLine);
                }
            }
            catch
            {
            }
        }
    }
}
