using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace PersonnelManagementSystem.Services
{
    public class ReCaptchaValidator
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public ReCaptchaValidator(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> IsCaptchaPassedAsync(string token)
        {
            var secretKey = _configuration["GoogleReCaptcha:SecretKey"];
            var client = _httpClientFactory.CreateClient();

            var content = new FormUrlEncodedContent(new[]
            {
                 new KeyValuePair<string, string>("secret", secretKey),
                 new KeyValuePair<string, string>("response", token)
            });

            var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
            var json = await response.Content.ReadAsStringAsync();
            var captchaResult = JsonSerializer.Deserialize<ReCaptchaResponse>(json);

            return captchaResult.success;
        }
    }

    public class ReCaptchaResponse
    {
        public bool success { get; set; }
        public float score { get; set; } // V3 için kullanılabilir
        public string action { get; set; }
        public string challenge_ts { get; set; }
        public string hostname { get; set; }
        public string[] errorCodes { get; set; }
    }

}
