using Microsoft.AspNetCore.Mvc;
using WebAppHabitudes.Models;
using WebAppHabitudes.Services;

namespace WebAppHabitudes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabitudesController : ControllerBase
    {
        private readonly HabitudeService _service;

        public HabitudesController(HabitudeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var habitudes = await _service.GetAllAsync();
            return Ok(habitudes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var habitude = await _service.GetByIdAsync(id);
            if (habitude == null)
                return NotFound();
            return Ok(habitude);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Habitude habitude)
        {
            var created = await _service.CreateAsync(habitude);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Habitude habitude)
        {
            if (id != habitude.Id)
                return BadRequest();

            var updated = await _service.UpdateAsync(habitude);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}