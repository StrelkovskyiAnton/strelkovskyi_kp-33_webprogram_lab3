using Lab2.Models;
using Lab2.Repositories.Interfaces;

namespace Lab2.Repositories.Loggers
{
    public class FigureRepositoryLoggingDecorator : IFigureRepository
    {
        private readonly IFigureRepository _inner;
        private readonly ILogger<FigureRepositoryLoggingDecorator> _logger;

        public FigureRepositoryLoggingDecorator(IFigureRepository inner, ILogger<FigureRepositoryLoggingDecorator> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<IEnumerable<Figure>> GetAllAsync()
        {
            _logger.LogInformation("Відбувся запит на отримання всіх фігур");
            return await _inner.GetAllAsync();
        }

        public async Task<Figure?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Було запитано фігуру з ID ({Id})", id);
            return await _inner.GetByIdAsync(id);
        }

        public async Task AddAsync(Figure figure)
        {
            _logger.LogInformation("Було додано нову фігуру");
            await _inner.AddAsync(figure);
        }

        public async Task UpdateAsync(Figure figure)
        {
            _logger.LogInformation("Було оновлено фігуру з ID ({Id})", figure.Id);
            await _inner.UpdateAsync(figure);
        }

        public async Task DeleteAsync(Figure figure)
        {
            _logger.LogWarning("Було видалено фігуру з ID ({Id})", figure.Id);
            await _inner.DeleteAsync(figure);
        }

        public async Task DeleteAllAsync()
        {
            _logger.LogWarning("Було видалено всі фігури");
            await _inner.DeleteAllAsync();
        }
    }
}
