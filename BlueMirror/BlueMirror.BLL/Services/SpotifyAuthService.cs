using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace Reflection.BLL.Services
{
    public class SpotifyAuthService
    {
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _tokenUrl;

        public SpotifyAuthService(IConfiguration configuration)
        {
            _clientId = configuration["Spotify:ClientId"];
            _clientSecret = configuration["Spotify:ClientSecret"];
            _tokenUrl = configuration["Spotify:TokenUrl"];
        }

        public async Task<string> GetAccessTokenAsync()
        {
            using var client = new HttpClient();

            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            var request = new HttpRequestMessage(HttpMethod.Post, _tokenUrl)
            {
                Content = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded")
            };

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            return obj["access_token"].ToString();
        }
    }
}
