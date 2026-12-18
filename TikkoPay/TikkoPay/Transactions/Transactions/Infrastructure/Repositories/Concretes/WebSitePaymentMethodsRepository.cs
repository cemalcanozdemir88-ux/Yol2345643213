using Dapper;
using Transactions.Infrastructure.Dtos;
using Transactions.Infrastructure.Repositories.Interfaces;

namespace Transactions.Infrastructure.Repositories.Concretes
{
    public class WebSitePaymentMethodsRepository : IWebSitePaymentMethodsRepository
    {
        private readonly DapperContext _dapperContext;

        public WebSitePaymentMethodsRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<WebSitePaymentMethodsDto> GetBySecretId(string clientId, string clientSecret)
        {
            using var connection = _dapperContext.CreateConnection();
            string query = @"select 
                                top 1 
                                wpm.Id,
                                wpm.WebSiteleriId,
                                wpm.PaymentMethodId,
                                w.YaririmKomisyonOrani,
	                            w.CekimKomisyonOrani,
                                w.BakiyeLimitor,
                                w.MinYatirimTutari,
                                w.MinCekimTutari
                             from WebSitePaymentMethods wpm
                             inner join WebSiteleri w on w.Id = wpm.WebSiteleriId
                             where 
                                    (wpm.ApiClientId = @ApiClientIdEnc or (wpm.ApiClientId = @ApiClientId and wpm.ApiClientId not like 'enc1:%'))
                                and (wpm.ApiClientSecret = @ApiClientSecretEnc or (wpm.ApiClientSecret = @ApiClientSecret and wpm.ApiClientSecret not like 'enc1:%')) 
                                and wpm.PaymentMethodId = @PaymentMethodId 
                                and wpm.SilindiMi = 0
                                and w.SilindiMi = 0";

            var parameters = new DynamicParameters();
            parameters.Add("@ApiClientId", clientId);
            parameters.Add("@ApiClientSecret", clientSecret);
            parameters.Add("@ApiClientIdEnc", Transactions.Helpers.SecretCrypto.Encrypt(clientId));
            parameters.Add("@ApiClientSecretEnc", Transactions.Helpers.SecretCrypto.Encrypt(clientSecret));
            parameters.Add("@PaymentMethodId", Constants.TikkoPaymentMethodId);

            return await connection.QueryFirstOrDefaultAsync<WebSitePaymentMethodsDto>(query, parameters);
        }
    }
}
