using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;

namespace Reflection.BLL.Services
{
    public class SpotifyService
    {
        private readonly ILogger<SpotifyService> _logger;
        private readonly SpotifyAuthService _authService;
        private readonly string _searchArtistUrl;
        private readonly string _getArtistAlbumsUrl;
        private readonly string _getAlbumTracksUrl;

        public SpotifyService(SpotifyAuthService authService, ILogger<SpotifyService> logger, IConfiguration configuration)
        {
            _authService = authService;
            _logger = logger;
            _searchArtistUrl = configuration["Spotify:SearchArtistUrl"];
            _getArtistAlbumsUrl = configuration["Spotify:GetArtistAlbumsUrl"];
            _getAlbumTracksUrl = configuration["Spotify:GetAlbumTracksUrl"];
        }

        //for getting the default artists on home page
        public async Task<JObject> GetArtistByIdAsync(string id)
        {
            var token = await _authService.GetAccessTokenAsync();
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"https://api.spotify.com/v1/artists/{id}";
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }
        public async Task<JObject> SearchArtistAsync(string query)
        {
            var token = await _authService.GetAccessTokenAsync();

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = string.Format(_searchArtistUrl, Uri.EscapeDataString(query));
            var json = await client.GetStringAsync(url);

            return JObject.Parse(json);
        }

        public async Task<JObject> GetArtistAlbumsAsync(string artistId)
        {
            var token = await _authService.GetAccessTokenAsync();

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = string.Format(_getArtistAlbumsUrl, artistId);
            var json = await client.GetStringAsync(url);

            return JObject.Parse(json);
        }

        public async Task<JArray> GetAlbumTracksAsync(string albumId)
        {
            var token = await _authService.GetAccessTokenAsync();

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = string.Format(_getAlbumTracksUrl, albumId);

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            return (JArray)obj["items"];
        }
    }
}
