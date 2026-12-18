using TikkoPayYonetici.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TikkoPayYonetici.Infrastructure.Configurations
{
    public class DepositTransactionConfiguration : IEntityTypeConfiguration<DepositTransaction>
    {
        public void Configure(EntityTypeBuilder<DepositTransaction> builder)
        {
            builder.ToTable("DepositTransactions");

            builder.HasKey(k => k.Id);
            builder.Property(k => k.WebSiteId).IsRequired();
            builder.Property(k => k.UserName).IsRequired(false).HasMaxLength(250);
            builder.Property(k => k.UserId).IsRequired(false).HasMaxLength(250);
            builder.Property(k => k.TransactionId).IsRequired(false).HasMaxLength(250);
            builder.Property(k => k.FullName).IsRequired(false).HasMaxLength(250);
            builder.Property(k => k.ClientId).IsRequired(false).HasMaxLength(250).HasConversion(v => TikkoPayYonetici.Core.SecretCrypto.Encrypt(v), v => TikkoPayYonetici.Core.SecretCrypto.Decrypt(v));
            builder.Property(k => k.ClientSecret).IsRequired(false).HasMaxLength(250).HasConversion(v => TikkoPayYonetici.Core.SecretCrypto.Encrypt(v), v => TikkoPayYonetici.Core.SecretCrypto.Decrypt(v));
            builder.Property(k => k.Hash).IsRequired(false).HasMaxLength(1500);
            builder.Property(k => k.Amount).IsRequired(false).HasMaxLength(250);
            builder.Property(k => k.IsCompleted).IsRequired(true).HasDefaultValue(false);
            builder.Property(k => k.KayitTarihi).HasColumnType("datetime").IsRequired();
        }
    }
}
