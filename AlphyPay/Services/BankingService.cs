using AlphyPay.Config;
using AlphyPay.Model;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AlphyPay.Services
{
    public class BankingService : IBankingService
    {
        private readonly HttpClient _httpClientService;
        private readonly AppSettings _appSettings;
        private readonly ILogger<BankingService> _logger;

        public BankingService(HttpClient httpClientService, IOptions<AppSettings> options, ILogger<BankingService> logger)
        {
            _httpClientService = httpClientService;
            _appSettings = options.Value;
            _httpClientService.Timeout = TimeSpan.FromSeconds(_appSettings.CallBackRequestTimeOut);
            _logger = logger;
        }

        public async Task<HttpResponseMessage> PostTransactionAsync(string url, DuitNowQrPaymentModel duitNowQrPaymentModel,string status ="99")
        {
            try
            {
                var payload = new TransactionPayload
                {
                    TransactionStatus = status,
                    Message = "",
                    MerchantId = duitNowQrPaymentModel.MerchantId,
                    MerchantRefId = duitNowQrPaymentModel.MerchantReferenceId,
                    InvoiceNumber = duitNowQrPaymentModel.InvoiceNumber,
                    TransactionId = GenerateTransactionId(),
                    PaymentAmount = duitNowQrPaymentModel.PaymentAmount,
                    PaymentDescription = duitNowQrPaymentModel.PaymentDescription,
                    Type = _appSettings.type,
                    PaymentMethod = _appSettings.paymentMethod,
                    Method = _appSettings.method,
                    Hash = duitNowQrPaymentModel.Hash
                };

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(payload, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                /// log the url and payload 
                _logger.LogInformation("Posting transaction to URL: {Url} with Payload: {Payload}", url, json);
                var response = await _httpClientService.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    //write response to log file
                    _logger.LogInformation("Transaction successful: {Response}", await response.Content.ReadAsStringAsync());

                    
                }
                else
                {
                    // write reponse to log
                    _logger.LogError("Transaction failed: {Response}", await response.Content.ReadAsStringAsync());
                }
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred: {Message}", ex.Message);
                throw;
            }
           
           
        }


        private string GenerateTransactionId()
        {
            int uniqueNumber = Random.Shared.Next(10000, 100000);
            return $"TXN{uniqueNumber}";
        }
    }

    public class TransactionPayload
    {
        public string TransactionStatus { get; set; }
        public string Message { get; set; }
        public long MerchantId { get; set; }
        public string MerchantRefId { get; set; }
        public string InvoiceNumber { get; set; }
        public string TransactionId { get; set; }
        public double PaymentAmount { get; set; }
        public string PaymentDescription { get; set; }
        public string Type { get; set; }
        public string PaymentMethod { get; set; }
        public string Method { get; set; }
        public string Hash { get; set; }
    }
}
