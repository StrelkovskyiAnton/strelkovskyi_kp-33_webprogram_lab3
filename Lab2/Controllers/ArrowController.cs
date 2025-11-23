using Lab2.DTOs;
using Lab2.Models;
using Lab2.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Lab2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArrowController : ControllerBase
    {
        private readonly IArrowRepository _repository;
        private readonly ApiBehaviorSettings _settings;

        public ArrowController(IArrowRepository repository, IOptions<ApiBehaviorSettings> settings)
        {
            _repository = repository;
            _settings = settings.Value;
        }

        // Повертає всі стрілки
        [HttpGet]
        public async Task<ActionResult<List<ArrowOutputDto>>> GetAll()
        {
            var arrows = await _repository.GetAllAsync();
            return Ok(WrapResponse(arrows.Select(a => new ArrowOutputDto
            {
                Id = a.Id,
                Thickness = a.Thickness,
                Type = a.Type,
                FirstEndXCoordinate = a.FirstEndXCoordinate,
                FirstEndYCoordinate = a.FirstEndYCoordinate,
                SecondEndXCoordinate = a.SecondEndXCoordinate,
                SecondEndYCoordinate = a.SecondEndYCoordinate
            })));
        }

        // Повертає стрілку з конкретним ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ArrowOutputDto>> GetById(int id)
        {
            var arrow = await _repository.GetByIdAsync(id);
            if (arrow == null)
            {
                return NotFound();
            }
            return Ok(WrapResponse(arrow));
        }

        // Додає нову стрілку
        [HttpPost]
        public async Task<ActionResult<ArrowOutputDto>> Add(ArrowCreateDto dto)
        {
            if (dto.Thickness > _settings.MaxArrowThickness)
            {
                return BadRequest($"Максимальна товщина стрілки — {_settings.MaxArrowThickness}");
            }    
                
            var arrow = new Arrow 
            {
                Thickness = dto.Thickness,
                Type = dto.Type,
                FirstEndXCoordinate = dto.FirstEndXCoordinate,
                FirstEndYCoordinate = dto.FirstEndYCoordinate,
                SecondEndXCoordinate = dto.SecondEndXCoordinate,
                SecondEndYCoordinate = dto.SecondEndYCoordinate
            };
            await _repository.AddAsync(arrow);
            return Ok(WrapResponse(new ArrowOutputDto 
            { 
                Id = arrow.Id,
                Thickness = dto.Thickness,
                Type = dto.Type,
                FirstEndXCoordinate = dto.FirstEndXCoordinate,
                FirstEndYCoordinate = dto.FirstEndYCoordinate,
                SecondEndXCoordinate = dto.SecondEndXCoordinate,
                SecondEndYCoordinate = dto.SecondEndYCoordinate
            }));
        }

        // Оновлює стрілку з конкретним ID
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ArrowCreateDto dto)
        {
            var arrow = await _repository.GetByIdAsync(id);
            if (arrow == null)
            {
                return NotFound();
            }
            if (dto.Thickness > _settings.MaxArrowThickness)
            {
                return BadRequest($"Максимальна товщина стрілки — {_settings.MaxArrowThickness}");
            }
            arrow.Thickness = dto.Thickness;
            arrow.Type = dto.Type;
            arrow.FirstEndXCoordinate = dto.FirstEndXCoordinate;
            arrow.FirstEndYCoordinate = dto.FirstEndYCoordinate;
            arrow.SecondEndXCoordinate = dto.SecondEndXCoordinate;
            arrow.SecondEndYCoordinate = dto.SecondEndYCoordinate;
            await _repository.UpdateAsync(arrow);
            return NoContent();
        }

        // Видаляє стрілку з конкретним ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var arrow = await _repository.GetByIdAsync(id);
            if (arrow == null)
            {
                return NotFound();
            }
            await _repository.DeleteAsync(arrow);
            return NoContent();
        }

        // Видаляє всі стрілки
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
