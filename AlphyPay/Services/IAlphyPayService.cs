using AlphyPay.DTOs;
using AlphyPay.Model;

namespace AlphyPay.Services
{
    [System.CodeDom.Compiler.GeneratedCode("NSwag", "14.6.1.0 (NJsonSchema v11.5.1.0 (Newtonsoft.Json v13.0.0.0))")]
    public interface IAlphyPayService
    {

        /// <summary>
        /// Get list of available bank
        /// </summary>

        /// <returns>Returns bank list</returns>

        Task<ICollection<BankModel>> GetBankListAsync();

        /// <summary>
        /// Gets the list of banks for a given country.
        /// </summary>

        /// <param name="countryId">ID of the country for which the bank list is to be retrieved.</param>

        /// <returns>Returns bank list</returns>

        Task<ICollection<BankModel>> GetBankList2Async(long countryId);



        /// <returns>OK</returns>

        Task<MerchantMaintenanceResponse> OnboardMerchantAsync(string code, MerchantOnboardingRequestDTO body);

        /// <summary>
        /// Create merchant account
        /// </summary>


        /// <returns>OK</returns>

        Task<MerchantOutgoingDTO> CreateMerchantAsync(MerchantIncomingDTO body);

        /// <summary>
        /// Retrieves the list of countries.
        /// </summary>

        /// <returns>OK</returns>

        Task<ICollection<DropDownListModel>> GetCountryListAsync();

        /// <summary>
        /// Captures a MAE payment.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}|{TransactionId}
        /// </summary>

        /// <param name="body">The model containing the details of the MAE payment.</param>

        /// <returns>OK</returns>

        Task CaptureMaePaymentAsync(MaePaymentModel body);

        /// <summary>
        /// Generates a dynamic DuitNow QR code.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}
        /// </summary>

        /// <param name="body">The model containing DuitNow QR payment details.</param>

        /// <returns>OK</returns>

        Task<DuitNowQrResultModel> DuitNowQrAsync(DuitNowQrPaymentModel body);

        /// <summary>
        /// Generates a callback URL for payment redirection.
        /// <br/>Hash format: {Token}|{MerchantId}|{InvoiceNumber}|{PaymentAmount(2 decimal place)}|{PaymentDescription}
        /// </summary>

        /// <param name="body">The model containing payment details.</param>

        /// <returns>OK</returns>

        Task<CallbackUrlModel> PayAsync(MerchantPaymentModel body);

        /// <summary>
        /// Queries the payment status.
        /// <br/>Hash format: {Token}|{MerchantId}/{MerchantReferenceId}|{InvoiceNumber}|{PaymentAmount(2 decimal
        /// <br/>place)}|{PaymentDescription}
        /// </summary>

        /// <param name="body">The query parameters for payment status.</param>

        /// <returns>OK</returns>

        Task<AlphyPayCallbackModel> QueryPaymentStatusAsync(QueryPaymentStatus body);

        /// <summary>
        /// Queries the payment status using a token.
        /// </summary>

        /// <param name="body">The query parameters for payment status.</param>

        /// <returns>OK</returns>

        Task<PaymentStatusModel> QueryPaymentStatusWithTokenAsync(QueryPaymentStatusWithToken body);

        /// <summary>
        /// Processes a Revenue Monster QuickPay request.
        /// </summary>

        /// <param name="body">The Revenue Monster QuickPay request data.</param>

        /// <returns>OK</returns>

        Task QuickPayAsync(QuickPayRequest body);

        /// <summary>
        /// Hash format: {Token}|{MerchantId}|{InvoiceNumber}|{PaymentAmount (in this case, put 0.00)}|{PaymentDescription}
        /// </summary>

        /// <param name="body">The model containing payment details.</param>

        /// <returns>OK</returns>

        Task ZeroAmountOrderAsync(ZeroAmountPaymentModel body);

        /// <summary>
        /// Generates and returns a new JWT access token for the caller
        /// </summary>


        /// <returns>OK</returns>

        Task<AccessTokenModel> GetAccessTokenAsync(GetApiTokenModel body);

    }
}
