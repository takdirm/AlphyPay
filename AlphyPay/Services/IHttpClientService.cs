using System.Threading.Tasks;

namespace AlphyPay.Services
{
    public interface IHttpClientService
    {
        Task<HttpResponseMessage> PostTransactionAsync(string url, object payload);
    }
}