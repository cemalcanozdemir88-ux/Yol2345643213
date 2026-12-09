using TikkoPayYonetici.Core.Interfaces;
using TikkoPayYonetici.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TikkoPayYonetici.Infrastructure
{
    public static class DIRegistration
    {
        public static IServiceCollection ConfigureInfrastructureLayerDiRegistration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddHttpContextAccessor();

            services.AddSingleton<TedarikciLogKuyrugu>();
            services.AddScoped<ITedarikciLogService, TedarikciLogService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IWebSiteleriRepository, WebSiteleriRepository>();
            services.AddScoped<ITedarikciRepository, TedarikciRepository>();
            services.AddScoped<IKullanicilarRepository, KullanicilarRepository>();
            services.AddScoped<IKullaniciYetkileriRepository, KullaniciYetkileriRepository>();
            services.AddScoped<IBankalarRepository, BankalarRepository>();
            services.AddScoped<IHavaleBankalariRepository, HavaleBankalariRepository>();
            services.AddScoped<IYatirimTalepleriRepository, YatirimTalepleriRepository>();
            services.AddScoped<IYatirimTalepleriManualRepository, YatirimTalepleriManualRepository>();
            services.AddScoped<ICekimTalepleriRepository, CekimTalepleriRepository>();
            services.AddScoped<IKasaHaraketleriRepository, KasaHaraketleriRepository>();
            services.AddScoped<IWebSiteKasaHaraketleriRepository, WebSiteKasaHaraketleriRepository>();
            services.AddScoped<IDepositTransactionRepository, DepositTransactionRepository>();
            services.AddScoped<IWithdrawTransactionRepository, WithdrawTransactionRepository>();
            services.AddScoped<IAffiliateRepository, AffiliateRepository>();
            services.AddScoped<IKullaniciOtpValuesRepository, KullaniciOtpValuesRepository>();
            services.AddScoped<IKullaniciBlackListsRepository, KullaniciBlackListsRepository>();
            services.AddScoped<IActionRequestLogRepository, ActionRequestLogRepository>();
            services.AddScoped<IKullaniciLoginRepository, KullaniciLoginRepository>();
            services.AddScoped<IKullaniciIpAdresleriRepository, KullaniciIpAdresleriRepository>();
            services.AddScoped<IWebSitePaymentMethodsRepository, WebSitePaymentMethodsRepository>();
            services.AddScoped<IWebSiteTedarikcileriRepository, WebSiteTedarikcileriRepository>();
            services.AddScoped<IWebSiteHavaleBankalariRepository, WebSiteHavaleBankalariRepository>();
            services.AddScoped<IWebSiteTedarikcileriManualRepository, WebSiteTedarikcileriManualRepository>();
            services.AddScoped<ITedarikciMutabakatRepository, TedarikciMutabakatRepository>();
            services.AddScoped<IWebSiteMutabakatRepository, WebSiteMutabakatRepository>();
            services.AddScoped<IPaymentMethodsRepository, PaymentMethodsRepository>();
            services.AddScoped<ISettingsV2Repository, SettingsV2Repository>();

            return services;
        }
    }
}
