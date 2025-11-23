using Lab2.Models;
using Lab2.Repositories.Interfaces;

namespace Lab2.Repositories.Loggers
{
    public class TextBlockRepositoryLoggingDecorator : ITextBlockRepository
    {
        private readonly ITextBlockRepository _inner;
        private readonly ILogger<TextBlockRepositoryLoggingDecorator> _logger;

        public TextBlockRepositoryLoggingDecorator(ITextBlockRepository inner, ILogger<TextBlockRepositoryLoggingDecorator> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<IEnumerable<TextBlock>> GetAllAsync()
        {
            _logger.LogInformation("Відбувся запит на отримання всіх текстових блоків");
            return await _inner.GetAllAsync();
        }

        public async Task<TextBlock?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Було запитано текстовий блок з ID ({Id})", id);
            return await _inner.GetByIdAsync(id);
        }

        public async Task AddAsync(TextBlock textBlock)
        {
            _logger.LogInformation("Було додано новий текстовий блок");
            await _inner.AddAsync(textBlock);
        }

        public async Task UpdateAsync(TextBlock textBlock)
        {
            _logger.LogInformation("Було оновлено текстовий блок з ID ({Id})", textBlock.Id);
            await _inner.UpdateAsync(textBlock);
        }

        public async Task DeleteAsync(TextBlock textBlock)
        {
            _logger.LogWarning("Було видалено текстовий блок з ID ({Id})", textBlock.Id);
            await _inner.DeleteAsync(textBlock);
        }

        public async Task DeleteAllAsync()
        {
            _logger.LogWarning("Було видалено всі текстові блоки");
            await _inner.DeleteAllAsync();
        }
    }
}
