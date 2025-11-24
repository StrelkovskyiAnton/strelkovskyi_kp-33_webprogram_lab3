using Lab2.Models;
using Lab2.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Repositories.Cachers
{
    public class FigureRepositoryCachingDecorator : IFigureRepository
    {
        private readonly IFigureRepository _inner;
        private readonly IMemoryCache _cache;

        public FigureRepositoryCachingDecorator(IFigureRepository inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<IEnumerable<Figure>> GetAllAsync()
        {
            return await _cache.GetOrCreateAsync("figures_all", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return _inner.GetAllAsync();
            });
        }

        public async Task<Figure?> GetByIdAsync(int id)
        {
            return await _cache.GetOrCreateAsync($"figure_{id}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return _inner.GetByIdAsync(id);
            });
        }

        public async Task AddAsync(Figure figure)
        {
            _cache.Remove("figures_all");
            await _inner.AddAsync(figure);
        }

        public async Task UpdateAsync(Figure figure)
        {
            _cache.Remove("figures_all");
            _cache.Remove($"figure_{figure.Id}");
            await _inner.UpdateAsync(figure);
        }

        public async Task DeleteAsync(Figure figure)
        {
            _cache.Remove("figures_all");
            _cache.Remove($"figure_{figure.Id}");
            await _inner.DeleteAsync(figure);
        }

        public async Task DeleteAllAsync()
        {
            _cache.Remove("figures_all");
            await _inner.DeleteAllAsync();
        }
    }
}
