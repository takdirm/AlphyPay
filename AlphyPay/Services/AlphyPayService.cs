using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AlphyPay.DTOs;
using AlphyPay.Model;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AlphyPay.Config;

namespace AlphyPay.Services
{
    public class AlphyPayService : IAlphyPayService
    {

        private readonly AppSettings _appSettings;
        private readonly ILogger<AlphyPayService> _logger;
        public AlphyPayService(IOptions<AppSettings> options, IConfiguration configuration, ILogger<AlphyPayService> logger)
        {
            _appSettings = options.Value;
            _logger = logger;
        }

        public Task<ICollection<BankModel>> GetBankListAsync()
        {
            var banks = new List<BankModel>
            {
                new BankModel { BankId = 1, BankDisplayName = "Test Bank A", ImageUrl = "https://example.com/bankA.png" },
                new BankModel { BankId = 2, BankDisplayName = "Test Bank B", ImageUrl = "https://example.com/bankB.png" }
            };
            return Task.FromResult((ICollection<BankModel>)banks);
        }

        public Task<ICollection<BankModel>> GetBankList2Async(long countryId)
        {
            var banks = new List<BankModel>
            {
                new BankModel { BankId = countryId * 10 + 1, BankDisplayName = $"Country {countryId} Bank A", ImageUrl = "https://example.com/bankA.png" }
            };
            return Task.FromResult((ICollection<BankModel>)banks);
        }

        public Task<MerchantMaintenanceResponse> OnboardMerchantAsync(string code, MerchantOnboardingRequestDTO body)
        {
            var response = new MerchantMaintenanceResponse
            {
                Status = "Success",
                StatusDesc = $"Merchant onboarded with code {code} and indicator {body.Indicator}"
            };
            return Task.FromResult(response);
        }

        public Task<MerchantOutgoingDTO> CreateMerchantAsync(MerchantIncomingDTO body)
        {
            var outgoing = new MerchantOutgoingDTO
            {
                Id = 12345,
                MerchantDTO = body.MerchantDTO
            };
            return Task.FromResult(outgoing);
        }

        public Task<ICollection<DropDownListModel>> GetCountryListAsync()
        {
            var countries = new List<DropDownListModel>
            {
                new DropDownListModel { DisplayName = "Malaysia", Value = 1 },
                new DropDownListModel { DisplayName = "Singapore", Value = 2 }
            };
            return Task.FromResult((ICollection<DropDownListModel>)countries);
        }

        public Task CaptureMaePaymentAsync(MaePaymentModel body)
        {
            // Dummy implementation: do nothing
            return Task.CompletedTask;
        }

        public Task<DuitNowQrResultModel> DuitNowQrAsync(DuitNowQrPaymentModel body)
        {
            _logger.LogInformation("Generating DuitNow QR for MerchantId: {MerchantId}, InvoiceNumber: {InvoiceNumber}, PaymentAmount: {PaymentAmount} , CallbackUrl: {CallbackUrl}",
                body.MerchantId, body.InvoiceNumber, body.PaymentAmount, body.CallbackUrl);
            var result = new DuitNowQrResultModel
            {
                QRCode = _appSettings.QRCode,
                QRString = _appSettings.QRString,
                RequestBody = body
                 
            };
            _logger.LogInformation("Generated DuitNow QR: {QRCode}, QRString: {QRString}", result.QRCode, result.QRString);

            return Task.FromResult(result);
        }

        public Task<CallbackUrlModel> PayAsync(MerchantPaymentModel body)
        {
            var callback = new CallbackUrlModel
            {
                CallbackUrl =  AlphyHelper.CallBackUrl
            };
            return Task.FromResult(callback);
        }

        public Task<AlphyPayCallbackModel> QueryPaymentStatusAsync(QueryPaymentStatus body)
        {
            var status = new AlphyPayCallbackModel
            {
                TransactionStatus = "Success",
                PaymentAmount = body.PaymentAmount,
                MerchantId = body.MerchantId,
                InvoiceNumber = body.InvoiceNumber,
                PaymentDescription = body.PaymentDescription
            };
            return Task.FromResult(status);
        }

        public Task<PaymentStatusModel> QueryPaymentStatusWithTokenAsync(QueryPaymentStatusWithToken body)
        {
            var status = new PaymentStatusModel
            {
                IsPaymentSuccess = true,
                IsPendingPayment = false,
                RedirectUrl = "https://example.com/paymentstatus?token=" + body.Token
            };
            return Task.FromResult(status);
        }

        public Task QuickPayAsync(QuickPayRequest body)
        {
            // Dummy implementation: do nothing
            return Task.CompletedTask;
        }

        public Task ZeroAmountOrderAsync(ZeroAmountPaymentModel body)
        {
            // Dummy implementation: do nothing
            return Task.CompletedTask;
        }

        public Task<AccessTokenModel> GetAccessTokenAsync(GetApiTokenModel body)
        {
            // Dummy user validation (replace with real validation as needed)
            if ( string.IsNullOrEmpty(body.Username)  || string.IsNullOrEmpty(body.Password))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("YourSuperSecretKey123thisistolongszieforsdfdsfhooasdfsadfasdf!"); // Use a secure key and store it safely
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, body.Username)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(token);

            var result = new AccessTokenModel
            {
                AccessToken = accessToken,
                ExpiresIn = 86400,
                TokenType = "Bearer"
            };
            return Task.FromResult(result);
        }
    }
}