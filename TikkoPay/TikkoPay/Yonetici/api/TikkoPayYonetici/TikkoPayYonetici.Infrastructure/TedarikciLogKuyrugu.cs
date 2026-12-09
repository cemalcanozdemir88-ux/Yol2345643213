using System.Threading.Channels;
using TikkoPayYonetici.Core.Models;

namespace TikkoPayYonetici.Infrastructure
{
    /// <summary>
    /// Tedarikçi logları için bellekte kuyruk. Çekim isteği veritabanı yazımını beklemez.
    /// Kuyruk dolarsa yeni log atılır; çekim akışı hiçbir durumda durmaz.
    /// </summary>
    public class TedarikciLogKuyrugu
    {
        private readonly Channel<AuditLog> _kanal = Channel.CreateBounded<AuditLog>(
            new BoundedChannelOptions(5000) { FullMode = BoundedChannelFullMode.Wait });

        public bool Ekle(AuditLog log) => _kanal.Writer.TryWrite(log);

        public ChannelReader<AuditLog> Okuyucu => _kanal.Reader;
    }
}
