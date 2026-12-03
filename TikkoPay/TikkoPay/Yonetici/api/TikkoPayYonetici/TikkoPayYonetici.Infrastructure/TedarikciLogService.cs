using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using TikkoPayYonetici.Core.Interfaces;
using TikkoPayYonetici.Core.Models;

namespace TikkoPayYonetici.Infrastructure
{
    public class TedarikciLogService : ITedarikciLogService
    {
        private const int MaxJsonLength = 12000;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TedarikciLogService(IServiceScopeFactory scopeFactory, IHttpContextAccessor httpContextAccessor)
        {
            _scopeFactory = scopeFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task YazAsync(string kaynak, string islem, Guid talepId, object detay)
        {
            try
            {
                var ctx = _httpContextAccessor.HttpContext;

                Guid? kullaniciId = null;
                if (Guid.TryParse(ctx?.User?.FindFirst(x => x.Type == "nameidentifier")?.Value, out var parsed))
                    kullaniciId = parsed;

                // Cloudflare arkasında RemoteIpAddress Cloudflare IP'si olur; gerçek IP başlıkta gelir.
                var ip = ctx?.Request?.Headers["CF-Connecting-IP"].FirstOrDefault()
                         ?? ctx?.Request?.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
                         ?? ctx?.Connection?.RemoteIpAddress?.ToString();

                var json = JsonSerializer.Serialize(detay, new JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                if (json.Length > MaxJsonLength)
                    json = json.Substring(0, MaxJsonLength) + "...(kesildi)";

                // Ayrı scope: istek içindeki DbContext'te bekleyen yarım değişiklikleri kaydetmemek için.
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                db.AuditLogs.Add(new AuditLog
                {
                    Id = Guid.NewGuid(),
                    KullaniciId = kullaniciId,
                    Action = Cut(islem, 50),
                    TableName = Cut($"Tedarikci:{kaynak}", 128),
                    EntityId = talepId,
                    NewValues = json,
                    Tarih = DateTime.Now,
                    IPAddress = Cut(ip, 50)
                });
                await db.SaveChangesAsync();
            }
            catch
            {
                // Log yazılamıyorsa çekim akışı etkilenmesin.
            }
        }

        private static string Cut(string? value, int max)
            => string.IsNullOrEmpty(value) ? string.Empty : (value.Length <= max ? value : value.Substring(0, max));
    }
}
