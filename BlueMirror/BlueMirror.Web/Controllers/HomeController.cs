using Microsoft.AspNetCore.Mvc;
using Reflection.BLL.Services;
using Reflection.Models.ViewModels;
using Reflection.Web.Controllers;

using Reflection.Web.Filters;

namespace Reflection.Web.Controllers
{
  
    public class HomeController : Controller
    {
      
        private readonly ILogger<HomeController> _logger;
        private readonly FavoriteService _favoriteService;
        private readonly IConfiguration _configuration;
        private readonly SpotifyService _spotifyService;
        private readonly SpotifyAuthService _spotifyAuthService;
    

        public HomeController(SpotifyService spotifyService, SpotifyAuthService spotifyAuthService, ILogger<HomeController> logger,FavoriteService favoriteService, IConfiguration configuration)
        {
            _spotifyService = spotifyService;
            _spotifyAuthService = spotifyAuthService;
            _logger = logger;
            _favoriteService = favoriteService;
            _configuration = configuration;
        }
        private readonly List<string> _defaultArtistNames = new()
{
            "Mohammed Rafi",
            "Lata Mangeshkar",
            "Asha Bhosle",
            "Arijit Singh",
            "P. B. Sreenivas",
            "C. Ashwath",
            "Taylor Swift",
            "Adele",
            "Ed Sheeran",
            "Bruno Mars",
            "Sonu Nigam",
            "Kumar Sanu",
            "S. Janaki",
            "Kishore Kumar"


};


        public async Task<IActionResult> Artists(string? searchArtist, int page = 1)
        {
            var allArtists = new List<ArtistViewModel>();


            if (string.IsNullOrEmpty(searchArtist))
            {
                foreach (var name in _defaultArtistNames)
                {
                    var data = await _spotifyService.SearchArtistAsync(name);
                    var artist = data["artists"]["items"].FirstOrDefault();

                    if (artist != null)
                    {
                        allArtists.Add(new ArtistViewModel
                        {
                            Id = artist["id"].ToString(),
                            Name = artist["name"].ToString(),
                            ImageUrl = artist["images"].Any() ? artist["images"][0]["url"].ToString() : ""
                        });
                    }
                }

            }
            else
            {
                var data = await _spotifyService.SearchArtistAsync(searchArtist);


                foreach (var item in data["artists"]["items"])
                {
                    allArtists.Add(new ArtistViewModel
                    {
                        Id = item["id"].ToString(),
                        Name = item["name"].ToString(),
                        ImageUrl = item["images"].Any() ? item["images"][0]["url"].ToString() : ""
                    });
                }
            }

               

            int pageSize = 14;
            var paginatedArtists = allArtists.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                

            ViewBag.HasMore = allArtists.Count > page * pageSize;
            ViewBag.CurrentPage = page;
            ViewBag.SearchQuery = searchArtist;

            return View(paginatedArtists);
        }


        public async Task<IActionResult> Albums(string id)
        {
            var data = await _spotifyService.GetArtistAlbumsAsync(id);
            var albums = new List<AlbumViewModel>();

            foreach (var item in data["items"])
            {
                albums.Add(new AlbumViewModel
                {
                    Id = item["id"].ToString(),
                    Name = item["name"].ToString(),
                    ImageUrl = item["images"].Any() ? item["images"][0]["url"].ToString() : ""
                });
            }

            return View(albums);
        }
        //Dispaying all tracks + playable tracks 

        public async Task<IActionResult> Tracks(string id)
        {
            var data = await _spotifyService.GetAlbumTracksAsync(id);

            var tracks = new List<TrackViewModel>();
            var userName = HttpContext.Session.GetString("Username");

            foreach (var item in data)
            {
                var trackId = item["id"]?.ToString();
                var trackName = item["name"]?.ToString();

                //username to check if it's favorited by this user 
                bool isFav = await _favoriteService.ExistsAsync(trackId, userName);

                tracks.Add(new TrackViewModel
                {
                    Id = trackId,
                    Name = trackName,
                    IsFavorite = isFav
                    
                });
            }
            
            ViewBag.TrackBaseUrl = _configuration["Spotify:TrackBaseUrl"]; // Sends the link

            return View(tracks);
        }

    }
}


