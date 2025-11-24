using Lab2.Models;
using Lab2.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Lab2.Repositories.Cachers
{
    public class TextBlockRepositoryCachingDecorator : ITextBlockRepository
    {
        private readonly ITextBlockRepository _inner;
        private readonly IMemoryCache _cache;

        public TextBlockRepositoryCachingDecorator(ITextBlockRepository inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<IEnumerable<TextBlock>> GetAllAsync()
        {
            return await _cache.GetOrCreateAsync("textBlocks_all", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return _inner.GetAllAsync();
            });
        }

        public async Task<TextBlock?> GetByIdAsync(int id)
        {
            return await _cache.GetOrCreateAsync($"textBlock_{id}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return _inner.GetByIdAsync(id);
            });
        }

        public async Task AddAsync(TextBlock textBlock)
        {
            _cache.Remove("textBlocks_all");
            await _inner.AddAsync(textBlock);
        }

        public async Task UpdateAsync(TextBlock textBlock)
        {
            _cache.Remove("textBlocks_all");
            _cache.Remove($"textBlock_{textBlock.Id}");
            await _inner.UpdateAsync(textBlock);
        }

        public async Task DeleteAsync(TextBlock textBlock)
        {
            _cache.Remove("textBlocks_all");
            _cache.Remove($"textBlock_{textBlock.Id}");
            await _inner.DeleteAsync(textBlock);
        }

        public async Task DeleteAllAsync()
        {
            _cache.Remove("textBlocks_all");
            await _inner.DeleteAllAsync();
        }
    }
}
