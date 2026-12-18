using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace TikkoPayCallbacks.Infrastructure.Helpers
{
    /// <summary>
    /// ApiClientId / ApiClientSecret degerlerini DB'de sifreli tutmak icin.
    /// Deterministik (ayni deger = ayni sifreli metin) oldugu icin WHERE ile aranabilir.
    /// Anahtar appsettings.json -> SecretCrypto:Key (base64, 32 byte). Anahtar yoksa hicbir sey sifrelenmez/cozulmez.
    /// Eski (sifrelenmemis) degerler oldugu gibi okunur, boylece gecis sirasinda akis bozulmaz.
    /// </summary>
    public static class SecretCrypto
    {
        public const string Prefix = "enc1:";
        private static byte[] _encKey;
        private static byte[] _macKey;

        public static bool Enabled => _encKey != null;

        public static void Init(string base64Key)
        {
            if (string.IsNullOrWhiteSpace(base64Key)) { _encKey = null; _macKey = null; return; }
            var master = Convert.FromBase64String(base64Key.Trim());
            if (master.Length != 32) throw new InvalidOperationException("SecretCrypto:Key 32 byte (base64) olmali.");
            using var h = new HMACSHA256(master);
            _encKey = h.ComputeHash(Encoding.UTF8.GetBytes("enc"));
            _macKey = h.ComputeHash(Encoding.UTF8.GetBytes("mac"));
        }

        public static string Encrypt(string plain)
        {
            if (string.IsNullOrEmpty(plain) || !Enabled) return plain;
            var data = Encoding.UTF8.GetBytes(plain);
            byte[] iv;
            using (var h = new HMACSHA256(_macKey)) iv = h.ComputeHash(data).Take(16).ToArray();
            using var aes = Aes.Create();
            aes.Key = _encKey; aes.IV = iv; aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;
            byte[] ct;
            using (var enc = aes.CreateEncryptor()) ct = enc.TransformFinalBlock(data, 0, data.Length);
            return Prefix + Convert.ToBase64String(iv.Concat(ct).ToArray());
        }

        public static string Decrypt(string value)
        {
            if (string.IsNullOrEmpty(value) || !value.StartsWith(Prefix, StringComparison.Ordinal)) return value;
            if (!Enabled) throw new InvalidOperationException("DB'de sifreli deger var ama SecretCrypto:Key ayarli degil.");
            var all = Convert.FromBase64String(value.Substring(Prefix.Length));
            var iv = all.Take(16).ToArray();
            var ct = all.Skip(16).ToArray();
            using var aes = Aes.Create();
            aes.Key = _encKey; aes.IV = iv; aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;
            byte[] data;
            using (var dec = aes.CreateDecryptor()) data = dec.TransformFinalBlock(ct, 0, ct.Length);
            byte[] check;
            using (var h = new HMACSHA256(_macKey)) check = h.ComputeHash(data).Take(16).ToArray();
            if (!check.SequenceEqual(iv)) throw new CryptographicException("SecretCrypto dogrulama hatasi (anahtar yanlis olabilir).");
            return Encoding.UTF8.GetString(data);
        }

        /// <summary>Audit log / log metinlerinde secret degerlerini maskeler.</summary>
        public static string Mask(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, "(\"(?:Api)?Client(?:Secret|Id)\"\\s*:\\s*\")[^\"]*(\")", "$1***$2", RegexOptions.IgnoreCase);
        }
    }
}
