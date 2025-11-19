using BlueMirror.DAL.Repository;
using Microsoft.EntityFrameworkCore;
using Reflection.DAL;
using Reflection.Models.Entities;
using System.Net.Http;

namespace Reflection.BLL.Services
{
    public class FavoriteService
    {
        private readonly FavoriteRepository _repository;

       
        public FavoriteService(FavoriteRepository repository, AppDbContext context)
        {
            _repository = repository;
           
        }

        //public async Task AddToFavoritesAsync(string trackId, string trackName)
        //{
        //    if (!await _repository.ExistsAsync(trackId))
        //    {
        //        var favorite = new Favorite
        //        {
        //            TrackId = trackId,
        //            TrackName = trackName
        //        };
        //        await _repository.AddAsync(favorite);
        //    }
        //}
        public async Task AddToFavoritesAsync(string trackId, string trackName, string username)
        {
            if (!await _repository.ExistsAsync(trackId, username))
            {
                var favorite = new Favorite
                {
                    TrackId = trackId,
                    TrackName = trackName,
                    Username = username
                };
                await _repository.AddAsync(favorite);
            }
        }
        public async Task RemoveFromFavoritesAsync(string trackId, string username)
        {
            var favorite = await _repository.GetByIdAsync(trackId, username);
            await _repository.RemoveAsync(favorite);
        }

        public async Task<List<Favorite>> GetFavoritesByUserAsync(string userName)
        {
            return await _repository.GetFavoritesByUserAsync(userName);
        }
        public async Task<List<Favorite>> GetFavoritesAsync(string userName)
        {
            return await _repository.GetFavoritesByUserAsync(userName);
        }

        public async Task<bool> ExistsAsync(string trackId, string userName)
        {
            return await _repository.ExistsAsync(trackId, userName);
        }
    }
}
