using Lab2.Models;
using Lab2.Repositories.Interfaces;

namespace Lab2.Repositories.Loggers
{
    public class ArrowRepositoryLoggingDecorator : IArrowRepository
    {
        private readonly IArrowRepository _inner;
        private readonly ILogger<ArrowRepositoryLoggingDecorator> _logger;

        public ArrowRepositoryLoggingDecorator(IArrowRepository inner, ILogger<ArrowRepositoryLoggingDecorator> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<IEnumerable<Arrow>> GetAllAsync()
        {
            _logger.LogInformation("Відбувся запит на отримання всіх стрілок");
            return await _inner.GetAllAsync();
        }

        public async Task<Arrow?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Було запитано стрілку з ID ({Id})", id);
            return await _inner.GetByIdAsync(id);
        }

        public async Task AddAsync(Arrow arrow)
        {
            _logger.LogInformation("Було додано нову стрілку");
            await _inner.AddAsync(arrow);
        }

        public async Task UpdateAsync(Arrow arrow)
        {
            _logger.LogInformation("Було оновлено стрілку з ID ({Id})", arrow.Id);
            await _inner.UpdateAsync(arrow);
        }

        public async Task DeleteAsync(Arrow arrow)
        {
            _logger.LogWarning("Було видалено стрілку з ID ({Id})", arrow.Id);
            await _inner.DeleteAsync(arrow);
        }

        public async Task DeleteAllAsync()
        {
            _logger.LogWarning("Було видалено всі стрілки");
            await _inner.DeleteAllAsync();
        }
    }
}
