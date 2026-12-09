using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using TikkoPayYonetici.Core.Interfaces;
using TikkoPayYonetici.Core.Models;

namespace TikkoPayYonetici.Infrastructure
{
    public class TedarikciLogService : ITedarikciLogService
    {
        private const int MaxJsonLength = 12000;

        private readonly TedarikciLogKuyrugu _kuyruk;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TedarikciLogService(TedarikciLogKuyrugu kuyruk, IHttpContextAccessor httpContextAccessor)
        {
            _kuyruk = kuyruk;
            _httpContextAccessor = httpContextAccessor;
        }

        public Task YazAsync(string kaynak, string islem, Guid talepId, object detay)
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

                var secenek = new JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                // istekNo: aynı panel isteğinden çıkan tüm kayıtlar aynı numarayı taşır.
                var node = JsonSerializer.SerializeToNode(detay, secenek);
                if (node is JsonObject obj)
                {
                    obj["istekNo"] = ctx?.TraceIdentifier;
                    obj["tarayici"] = ctx?.Request?.Headers["User-Agent"].ToString();
                }

                var json = node?.ToJsonString(secenek) ?? string.Empty;
                if (json.Length > MaxJsonLength)
                    json = json.Substring(0, MaxJsonLength) + "...(kesildi)";

                // Veritabanına arka planda yazılır (TedarikciLogYazici); burada beklenmez.
                _kuyruk.Ekle(new AuditLog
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
            }
            catch
            {
                // Log hazırlanamazsa çekim akışı etkilenmesin.
            }

            return Task.CompletedTask;
        }

        private static string Cut(string? value, int max)
            => string.IsNullOrEmpty(value) ? string.Empty : (value.Length <= max ? value : value.Substring(0, max));
    }
}
