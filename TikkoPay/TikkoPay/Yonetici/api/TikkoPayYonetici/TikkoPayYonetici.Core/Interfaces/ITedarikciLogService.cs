namespace TikkoPayYonetici.Core.Interfaces
{
    /// <summary>
    /// Tedarikçiye giden çekim istek/cevaplarını ve yönlendirme işlemlerini AuditLogs tablosuna yazar.
    /// Kendi bağlantısını kullanır (çağıranın DbContext'indeki bekleyen değişiklikleri kaydetmez) ve hata fırlatmaz.
    /// </summary>
    public interface ITedarikciLogService
    {
        /// <param name="kaynak">Örn. "Lux", "Fix", "ViPay", "Flux", "Yonlendirme". TableName = "Tedarikci:{kaynak}".</param>
        /// <param name="islem">"Request", "Response", "Error", "Yonlendirme", "YonlendirmeHata".</param>
        /// <param name="talepId">YatirimCekimTalepleri.Id (AuditLogs.EntityId).</param>
        /// <param name="detay">JSON'a çevrilip NewValues'a yazılır. Gizli anahtar/imza koyma.</param>
        Task YazAsync(string kaynak, string islem, Guid talepId, object detay);
    }
}
