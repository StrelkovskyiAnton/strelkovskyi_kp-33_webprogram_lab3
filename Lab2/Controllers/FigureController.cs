using Lab2.DTOs;
using Lab2.Models;
using Lab2.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Lab2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FigureController : Controller
    {
        private readonly IFigureRepository _repository;
        private readonly ApiBehaviorSettings _settings;

        public FigureController(IFigureRepository repository, IOptions<ApiBehaviorSettings> settings)
        {
            _repository = repository;
            _settings = settings.Value;
        }

        // Повертає всі фігури
        [HttpGet]
        public async Task<ActionResult<List<FigureOutputDto>>> GetAll()
        {
            var figures = await _repository.GetAllAsync();
            return Ok(WrapResponse(figures.Select(a => new FigureOutputDto
            {
                Id = a.Id,
                Shape = a.Shape,
                XCoordinate = a.XCoordinate,
                YCoordinate = a.YCoordinate,
                Color = a.Color,
                Height = a.Height,
                Width = a.Width
            })));
        }

        // Повертає фігуру з конкретним ID
        [HttpGet("{id}")]
        public async Task<ActionResult<FigureOutputDto>> GetById(int id)
        {
            var figure = await _repository.GetByIdAsync(id);
            if (figure == null)
            {
                return NotFound();
            }
            return Ok(WrapResponse(figure));
        }

        // Додає нову фігуру
        [HttpPost]
        public async Task<ActionResult<FigureOutputDto>> Add(FigureCreateDto dto)
        {
            if (_settings.ForbiddenFigureShapes.Contains(dto.Shape))
            {
                return BadRequest($"Фігура типу '{dto.Shape}' заборонена конфігурацією сервера.");
            }
            var figure = new Figure
            {
                Width = dto.Width,
                Height = dto.Height,
                Shape = dto.Shape,
                Color = dto.Color,
                XCoordinate = dto.XCoordinate,
                YCoordinate = dto.YCoordinate
            };
            await _repository.AddAsync(figure);
            return Ok(WrapResponse(new FigureOutputDto
            {
                Id = figure.Id,
                Width = dto.Width,
                Height = dto.Height,
                Shape = dto.Shape,
                Color = dto.Color,
                XCoordinate = dto.XCoordinate,
                YCoordinate = dto.YCoordinate
            }));
        }

        // Оновлює фігуру з конкретним ID
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FigureCreateDto dto)
        {
            var figure = await _repository.GetByIdAsync(id);
            if (figure == null)
            {
                return NotFound();
            }
            if (_settings.ForbiddenFigureShapes.Contains(dto.Shape))
            {
                return BadRequest($"Фігура типу '{dto.Shape}' заборонена конфігурацією сервера.");
            }
            figure.Width = dto.Width;
            figure.Height = dto.Height;
            figure.Shape = dto.Shape;
            figure.Color = dto.Color;
            figure.XCoordinate = dto.XCoordinate;
            figure.YCoordinate = dto.YCoordinate;
            await _repository.UpdateAsync(figure);
            return NoContent();
        }

        // Видаляє фігуру з конкретним ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var figure = await _repository.GetByIdAsync(id);
            if (figure == null)
            {
                return NotFound();
            }
            await _repository.DeleteAsync(figure);
            return NoContent();
        }

        // Видаляє всі фігури
        [HttpDelete]
        public async Task<IActionResult> DeleteAll()
        {
            if (!_settings.AllowDeleteAll)
                return BadRequest("Функція видалення всіх об'єктів вимкнена.");
            await _repository.DeleteAllAsync();
            return NoContent();
        }

        private object WrapResponse(object data)
        {
            if (_settings.IncludeDebugInfo)
            {
                return new
                {
                    data,
                    debug = new
                    {
                        requestId = Guid.NewGuid(),
                        serverTime = DateTime.UtcNow
                    }
                };
            }

            return data;
        }
    }
}
