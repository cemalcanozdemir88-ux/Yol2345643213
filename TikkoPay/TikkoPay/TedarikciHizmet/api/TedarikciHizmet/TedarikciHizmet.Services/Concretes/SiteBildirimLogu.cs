using System.Text.Json;

namespace TedarikciHizmet.Services.Concretes
{
    // Siteye giden onay/iptal bildirimlerinin istek ve cevap kaydı.
    // Önce: <uygulama klasörü>/logs/site-bildirim/yyyy-MM-dd.txt (günde bir dosya, satır başına bir kayıt).
    // Klasör oluşturulamaz/yazılamazsa sırayla şu klasörler denenir:
    //   1) %ProgramData%\TedarikciHizmet\site-bildirim
    //   2) <geçici klasör>\TedarikciHizmet\site-bildirim   (IIS havuzu için her zaman yazılabilir)
    // Hiçbiri olmazsa bildirim akışı yine bozulmaz. Hangi klasörün kullanıldığı
    // ve olan hatalar, aynı klasördeki "log-durum.txt" dosyasına yazılır.
    internal static class SiteBildirimLogu
    {
        private static readonly object _kilit = new();

        private static IEnumerable<string> AdayKlasorler()
        {
            yield return Path.Combine(AppContext.BaseDirectory, "logs", "site-bildirim");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "TedarikciHizmet", "site-bildirim");
            yield return Path.Combine(Path.GetTempPath(), "TedarikciHizmet", "site-bildirim");
        }

        public static void Yaz(string tur, string url, string istekGovdesi, int? httpKodu, string? cevap, long ms, string? hata)
        {
            string satir;
            try
            {
                satir = JsonSerializer.Serialize(new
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
            }
            catch
            {
                return;
            }

            var denemeHatalari = new List<string>();

            foreach (var klasor in AdayKlasorler())
            {
                try
                {
                    Directory.CreateDirectory(klasor);

                    lock (_kilit)
                    {
                        File.AppendAllText(Path.Combine(klasor, $"{DateTime.Now:yyyy-MM-dd}.txt"), satir + Environment.NewLine);
                    }

                    if (denemeHatalari.Count > 0)
                        DurumYaz(klasor, $"Log buraya yazıldı; önceki klasörler yazılamadı: {string.Join(" | ", denemeHatalari)}");

                    return;
                }
                catch (Exception ex)
                {
                    denemeHatalari.Add($"{klasor} -> {ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        private static void DurumYaz(string klasor, string mesaj)
        {
            try
            {
                lock (_kilit)
                {
                    File.AppendAllText(Path.Combine(klasor, "log-durum.txt"),
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {mesaj}{Environment.NewLine}");
                }
            }
            catch
            {
            }
        }
    }
}
