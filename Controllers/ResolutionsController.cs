using Microsoft.AspNetCore.Mvc;
using NewYeaResolutionsApi.Models;
using NewYeaResolutionsApi.Services;

namespace NewYearResolutionsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResolutionsController : ControllerBase
{
    // A) GET ALL + FILTER
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? isDone, [FromQuery] string? title)
    {
        var items = ResolutionStore.Resolutions.AsEnumerable();

        if (isDone != null)
        {
            if (!bool.TryParse(isDone, out bool done))
            {
                return BadRequest(new
                {
                    error = "BadRequest",
                    message = "Validation failed.",
                    details = new[] { "isDone must be true or false" }
                });
            }
            items = items.Where(r => r.IsDone == done);
        }

        if (!string.IsNullOrWhiteSpace(title))
        {
            items = items.Where(r => r.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(new { items });
    }

    // B) GET BY ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Validation failed.",
                details = new[] { "id must be greater than zero" }
            });


        var item = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);    

        if (item == null) 
                return NotFound(new
                {
                    error = "NotFound",
                    message = "Resolution not found.",
                    details = new[] { $"id {id} not found " }
                });

        return Ok(item);
    }

    // C) CREATE
    [HttpPost]
    public IActionResult Create([FromBody] ResolutionCreateDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Validation failed.",
                details = new[] { "title is required" }
            });

        var resolution = new Resolution
                {
                    Id = ResolutionStore.NextId++,
                    Title = dto.Title.Trim(),
                    IsDone = false,
                    CreatedAt = DateTime.UtcNow,
                };

                ResolutionStore.Resolutions.Add(resolution);

                return CreatedAtAction(nameof(GetById), new { id = resolution.Id }, resolution);

            }



            // D) UPDATE
            [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ResolutionUpdateDto dto)
    {
        if (id <= 0 || dto?.Id == null)
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Validation failed.",
                details = new[] { "id is required" }
            });

        if (id != dto.Id)
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Route id does not match body id.",
                details = new[] { $"route id: {id}", $"body id: {dto.Id}" }
            });

        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Validation failed.",
                details = new[] { "title is required" }
            });

        var item = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);
        if (item == null)
            return NotFound(new
            {
                error = "NotFound",
                message = "Resolution not found.",
                details = new[] { $"id {id} not found" }
            });

        item.Title = dto.Title.Trim();
        item.IsDone = dto.IsDone;
        item.UpdatedAt = DateTime.UtcNow;

        return Ok(item);
    }

    // B) GET BY ID
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new
            {
                error = "BadRequest",
                message = "Validation failed.",
                details = new[] { "id must be greater than zero" }
            });

        var item = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);

                    if (item == null)
                        return NotFound(new
                        {
                            error = "NotFound",
                            message = "Resolution not found.",
                            details = new[] { $"id {id} not found " }
                        });

                    ResolutionStore.Resolutions.Remove(item);
                    return NoContent();
                }
            }

    