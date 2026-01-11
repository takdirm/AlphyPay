using AlphyPay.Model;
using System.Threading.Tasks;

namespace AlphyPay.Services
{
    public interface IBankingService
    {
        Task<HttpResponseMessage> PostTransactionAsync(string url, DuitNowQrPaymentModel duitNowQrPaymentModel, string status = "99");
    }
}
