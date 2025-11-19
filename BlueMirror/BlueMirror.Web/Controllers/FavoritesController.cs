using Microsoft.AspNetCore.Mvc;
using Reflection.BLL.Services;
using Reflection.Models.Entities;
using Reflection.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Reflection.Web.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly FavoriteService _favoritesService;
        private readonly SpotifyService _spotifyService;
        private readonly IConfiguration _configuration;
        public FavoritesController(FavoriteService favoritesService, SpotifyService spotifyService, IConfiguration configuration)
        {
            _favoritesService = favoritesService;
            _spotifyService = spotifyService;
            _configuration = configuration;
        }


        //[HttpPost]
        //public async Task<IActionResult> Add(string trackId,string trackName)
        //{


        //    if (!string.IsNullOrEmpty(trackId) && !string.IsNullOrEmpty(trackName) )
        //    {
        //        await _favoritesService.AddToFavoritesAsync(trackId, trackName);
        //        TempData["Message"] = "Added To Favorites!";
        //        //ViewBag.Message cant be used since it is redirecting. only TempData works here;
        //    }

        //    return RedirectToAction("List");
        //}

        [HttpPost]
        public async Task<IActionResult> Add(string trackId, string trackName)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!string.IsNullOrEmpty(trackId) && !string.IsNullOrEmpty(trackName))
            {
                await _favoritesService.AddToFavoritesAsync(trackId, trackName, username);
                TempData["Message"] = "Added To Favorites!";
            }

            return RedirectToAction("List");
        }

        //[HttpPost]//httpDelete can't be used with HTML forms, it needs js 
        //public async Task<IActionResult> Remove(string trackId)
        //{


        //    if (!string.IsNullOrEmpty(trackId) )
        //    {
        //        await _favoritesService.RemoveFromFavoritesAsync(trackId);
        //        TempData["Message"] = "Removed from Favorites!";
        //        //ViewBag.Message = "Removed from Favorites!";
        //    }

        //    return RedirectToAction("List");
        //}

        [HttpPost]
        public async Task<IActionResult> Remove(string trackId)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!string.IsNullOrEmpty(trackId))
            {
                await _favoritesService.RemoveFromFavoritesAsync(trackId, username);
                TempData["Message"] = "Removed from Favorites!";
            }

            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var username = HttpContext.Session.GetString("Username");
            var FirstName = HttpContext.Session.GetString("FirstName");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            ViewBag.TrackBaseUrl = _configuration["Spotify:TrackBaseUrl"];
            ViewBag.Username = username;
            ViewBag.FirstName = FirstName;
            var favorites = await _favoritesService.GetFavoritesByUserAsync(username);
            return View(favorites);
        }
    }
}
