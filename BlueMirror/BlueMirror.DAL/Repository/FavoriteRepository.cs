using Microsoft.EntityFrameworkCore;
using Reflection.DAL;
using Reflection.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlueMirror.DAL.Repository
{
    public class FavoriteRepository
    {
        private readonly AppDbContext _context;

        public FavoriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Favorite favorite)
        {
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Favorite favorite)
        {
            if(favorite!=null)
            {
                _context.Favorites.Remove(favorite);
            }
           
            await _context.SaveChangesAsync();
        }

        //public async Task<Favorite?> GetByIdAsync(string trackId)
        //{
        //    return await _context.Favorites.FirstOrDefaultAsync(f => f.TrackId == trackId);

        //}
        public async Task<Favorite?> GetByIdAsync(string trackId, string username)
        {
            return await _context.Favorites.FirstOrDefaultAsync(f => f.TrackId == trackId && f.Username == username);
        }

        //public async Task<bool> ExistsAsync(string trackId)
        //{
        //    return await _context.Favorites.AnyAsync(f => f.TrackId == trackId);
        //}
        public async Task<bool> ExistsAsync(string trackId, string username)
        {
            return await _context.Favorites.AnyAsync(f => f.TrackId == trackId && f.Username == username);
        }


        //public async Task<List<Favorite>> GetFavoritesAsync()
        //{
        //    return await _context.Favorites.ToListAsync();
        //}
        public async Task<List<Favorite>> GetFavoritesByUserAsync(string username)
        {
            return await _context.Favorites.Where(f => f.Username == username).ToListAsync();
        }
    }
}
