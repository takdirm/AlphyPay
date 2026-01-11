using AlphyPay.Config;
using AlphyPay.DTOs;
using AlphyPay.Model;
using AlphyPay.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace AlphyPay.Controllers
{
    [ApiController]
    public partial class AlphyPayController : ControllerBase
    {
        private readonly IAlphyPayService _aplhyPayService;
        private readonly IBankingService _bankingService;
        private readonly AppSettings _appSettings;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public AlphyPayController(
            IAlphyPayService aplhyPayService,
            IBankingService bankingService,
            IOptions<AppSettings> options,
            IServiceScopeFactory serviceScopeFactory)
        {
            _aplhyPayService = aplhyPayService;
            _bankingService = bankingService;
            _appSettings = options.Value;
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Get list of available bank
        /// </summary>
        /// <returns>Returns bank list</returns>
        [HttpGet, Route("Bank/getBankList")]
        public Task<ICollection<BankModel>> GetBankList()
        {
            return _aplhyPayService.GetBankListAsync();
        }

        /// <summary>
        /// Gets the list of banks for a given country.
        /// </summary>
        /// <param name="countryId">ID of the country for which the bank list is to be retrieved.</param>
        /// <returns>Returns bank list</returns>
        [HttpGet, Route("Bank/getBankList/{countryId}")]
        public Task<ICollection<BankModel>> GetBankList2(long countryId)
        {
            return _aplhyPayService.GetBankList2Async(countryId);
        }

        /// <returns>OK</returns>
        [HttpPost, Route("DuitNowSettlement/onboardMerchant")]
        public Task<MerchantMaintenanceResponse> OnboardMerchant([FromQuery] string code, [FromBody] MerchantOnboardingRequestDTO body)
        {
            return _aplhyPayService.OnboardMerchantAsync(code, body);
        }

        /// <summary>
        /// Create merchant account
        /// </summary>
        /// <returns>OK</returns>
        [HttpPost, Route("Merchant/createMerchant")]
        public Task<MerchantOutgoingDTO> CreateMerchant([FromBody] MerchantIncomingDTO body)
        {
            return _aplhyPayService.CreateMerchantAsync(body);
        }

        /// <summary>
        /// Retrieves the list of countries.
        /// </summary>
        /// <returns>OK</returns>
        [HttpGet, Route("Merchant/getCountryList")]
        public Task<ICollection<DropDownListModel>> GetCountryList()
        {
            return _aplhyPayService.GetCountryListAsync();
        }

        /// <summary>
        /// Captures a MAE payment.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}|{TransactionId}
        /// </summary>
        /// <param name="body">The model containing the details of the MAE payment.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/captureMaePayment")]
        public Task CaptureMaePayment([FromBody] MaePaymentModel body)
        {
            return _aplhyPayService.CaptureMaePaymentAsync(body);
        }

        /// <summary>
        /// Generates a dynamic DuitNow QR code.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}
        /// </summary>
        /// <param name="body">The model containing DuitNow QR payment details.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/duitNowQr")]
        public Task<DuitNowQrResultModel> DuitNowQr([FromBody] DuitNowQrPaymentModel body)
        {
            AlphyHelper.CallBackUrl = body.CallbackUrl;


           // Fire - and - forget: run the callback after the specified wait time asynchronously
           _ = Task.Run(async () =>
           {

               using (var scope = _serviceScopeFactory.CreateScope())
               {
                   var bankingService = scope.ServiceProvider.GetRequiredService<IBankingService>();
                   await Task.Delay(TimeSpan.FromSeconds(_appSettings.responseWaitTimeInSeconds));
                   await bankingService.PostTransactionAsync(AlphyHelper.CallBackUrl, body,"99");
               }
           });

            // Fire - and - forget: run the callback after the specified wait time asynchronously
            _ = Task.Run(async () =>
            {

                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    int totalWaitTime = _appSettings.responseWaitTimeInSeconds + 30;
                    var bankingService = scope.ServiceProvider.GetRequiredService<IBankingService>();
                    await Task.Delay(TimeSpan.FromSeconds(totalWaitTime));
                    await bankingService.PostTransactionAsync(AlphyHelper.CallBackUrl, body, "00");
                }
            });

            return _aplhyPayService.DuitNowQrAsync(body);
        }

        /// <summary>
        /// Generates a callback URL for payment redirection.
        /// <br/>Hash format: {Token}|{MerchantId}|{InvoiceNumber}|{PaymentAmount(2 decimal place)}|{PaymentDescription}
        /// </summary>
        /// <param name="body">The model containing payment details.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/pay")]
        public Task<CallbackUrlModel> Pay([FromBody] MerchantPaymentModel body)
        {
            return _aplhyPayService.PayAsync(body);
        }

        /// <summary>
        /// Queries the payment status.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}
        /// </summary>
        /// <param name="body">The query parameters for payment status.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/queryPaymentStatus")]
        public Task<AlphyPayCallbackModel> QueryPaymentStatus([FromBody] QueryPaymentStatus body)
        {
            return _aplhyPayService.QueryPaymentStatusAsync(body);
        }

        /// <summary>
        /// Queries the payment status using a token.
        /// </summary>
        /// <param name="body">The query parameters for payment status.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/queryPaymentStatusWithToken")]
        public Task<PaymentStatusModel> QueryPaymentStatusWithToken([FromBody] QueryPaymentStatusWithToken body)
        {
            return _aplhyPayService.QueryPaymentStatusWithTokenAsync(body);
        }

        /// <summary>
        /// Processes a Revenue Monster QuickPay request.
        /// </summary>
        /// <param name="body">The Revenue Monster QuickPay request data.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/quickPay")]
        public Task QuickPay([FromBody] QuickPayRequest body)
        {
            return _aplhyPayService.QuickPayAsync(body);
        }

        /// <summary>
        /// Hash format: {Token}|{MerchantId}|{InvoiceNumber}|{PaymentAmount (in this case, put 0.00)}|{PaymentDescription}
        /// </summary>
        /// <param name="body">The model containing payment details.</param>
        /// <returns>OK</returns>
        [HttpPost, Route("Payment/zeroAmountOrder")]
        public Task ZeroAmountOrder([FromBody] ZeroAmountPaymentModel body)
        {
            return _aplhyPayService.ZeroAmountOrderAsync(body);
        }

        /// <summary>
        /// Generates and returns a new JWT access token for the caller
        /// </summary>
        /// <returns>OK</returns>
        [HttpPost, Route("Token/getAccessToken")]
        public Task<AccessTokenModel> GetAccessToken([FromBody] GetApiTokenModel body)
        {
            return _aplhyPayService.GetAccessTokenAsync(body);
        }
    }
}
