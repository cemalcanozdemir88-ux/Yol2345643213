using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;
using System.Net;

namespace Transactions.Helpers
{
    /// <summary>
    /// Cekim (Withdraw) istegini sadece appsettings.json "AllowedWithdrawIps" listesindeki IP'lerden kabul eder.
    /// Liste bos ya da tanimli degilse kisitlama uygulanmaz.
    /// </summary>
    public class AllowedWithdrawIpFilter : IActionFilter
    {
        private readonly HashSet<IPAddress> _allowed;

        public AllowedWithdrawIpFilter(IConfiguration configuration)
        {
            _allowed = new HashSet<IPAddress>();
            var list = configuration.GetSection("AllowedWithdrawIps").Get<string[]>() ?? Array.Empty<string>();
            foreach (var item in list)
            {
                if (IPAddress.TryParse(item?.Trim(), out var ip))
                {
                    _allowed.Add(ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip);
                }
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (_allowed.Count == 0)
            {
                return;
            }

            var remote = context.HttpContext.Connection.RemoteIpAddress;
            if (remote != null && remote.IsIPv4MappedToIPv6)
            {
                remote = remote.MapToIPv4();
            }

            if (remote == null || !_allowed.Contains(remote))
            {
                Log.Warning("Cekim istegi izinsiz IP'den reddedildi: {Ip}", remote?.ToString() ?? "unknown");
                context.Result = new ObjectResult(new { Success = false, Message = "Forbidden" })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
