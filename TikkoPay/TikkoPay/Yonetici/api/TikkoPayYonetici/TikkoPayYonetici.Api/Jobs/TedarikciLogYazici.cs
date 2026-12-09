using TikkoPayYonetici.Core.Models;
using TikkoPayYonetici.Infrastructure;

namespace TikkoPayYonetici.Api.Jobs
{
    /// <summary>Kuyruktaki tedarikçi loglarını arka planda toplu olarak AuditLogs tablosuna yazar.</summary>
    public class TedarikciLogYazici : BackgroundService
    {
        private const int TopluBoyut = 100;

        private readonly TedarikciLogKuyrugu _kuyruk;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TedarikciLogYazici> _logger;

        public TedarikciLogYazici(TedarikciLogKuyrugu kuyruk, IServiceScopeFactory scopeFactory, ILogger<TedarikciLogYazici> logger)
        {
            _kuyruk = kuyruk;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (await _kuyruk.Okuyucu.WaitToReadAsync(stoppingToken))
                    await YazAsync();
            }
            catch (OperationCanceledException)
            {
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await base.StopAsync(cancellationToken);

            // Uygulama kapanırken (deploy / recycle) kuyrukta kalanları yaz.
            while (!cancellationToken.IsCancellationRequested && _kuyruk.Okuyucu.Count > 0)
                await YazAsync();
        }

        private async Task YazAsync()
        {
            var liste = new List<AuditLog>(TopluBoyut);
            while (liste.Count < TopluBoyut && _kuyruk.Okuyucu.TryRead(out var log))
                liste.Add(log);

            if (liste.Count == 0) return;

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.AuditLogs.AddRange(liste);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Buradan hata fırlarsa .NET 6 tüm uygulamayı durdurur; o yüzden yutulur.
                _logger.LogWarning(ex, "Tedarikçi logu yazılamadı ({Adet} kayıt)", liste.Count);
            }
        }
    }
}
