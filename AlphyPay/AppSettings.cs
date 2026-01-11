namespace AlphyPay.Config
{
    public class AppSettings
    {
       
        public string QRCode { get; set; }
        public string QRString { get; set; }

        public int Port { get; set; } = 4082;
        public string Host { get; set; } = "localhost";

        public string type { get; set; } = "ewallet";
        public string method { get; set; } = "ThaiQR";

        public int CallBackRequestTimeOut { get; set; } = 30;

        public string paymentMethod { get; set; } = "allsystem";

        public int responseWaitTimeInSeconds { get; set; } = 10;

    }
}