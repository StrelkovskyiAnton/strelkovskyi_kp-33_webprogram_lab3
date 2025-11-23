using Lab2.Models;
using Lab2.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Repositories.Cachers
{
    public class ArrowRepositoryCachingDecorator : IArrowRepository
    {
        private readonly IArrowRepository _inner;
        private readonly IMemoryCache _cache;

        public ArrowRepositoryCachingDecorator(IArrowRepository inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<IEnumerable<Arrow>> GetAllAsync()
        {
            return await _cache.GetOrCreateAsync("arrows_all", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                return _inner.GetAllAsync();
            });
        }

        public async Task<Arrow?> GetByIdAsync(int id)
        {
            return await _cache.GetOrCreateAsync($"arrow_{id}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                return _inner.GetByIdAsync(id);
            });
        }

        public async Task AddAsync(Arrow arrow)
        {
            _cache.Remove("arrows_all");
            await _inner.AddAsync(arrow);
        }

        public async Task UpdateAsync(Arrow arrow)
        {
            _cache.Remove("arrows_all");
            _cache.Remove($"arrow_{arrow.Id}");
            await _inner.UpdateAsync(arrow);
        }

        public async Task DeleteAsync(Arrow arrow)
        {
            _cache.Remove("arrows_all");
            _cache.Remove($"arrow_{arrow.Id}");
            await _inner.DeleteAsync(arrow);
        }

        public async Task DeleteAllAsync()
        {
            _cache.Remove("arrows_all");
            await _inner.DeleteAllAsync();
        }
    }

}
