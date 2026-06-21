using Microsoft.AspNetCore.Mvc;
using PoprawaKolokwiumAPBD.Exceptions;
using PoprawaKolokwiumAPBD.Services;

namespace PoprawaKolokwiumAPBD.Controllers;

[ApiController]
[Route("[controller]")]
public class CharactersController : ControllerBase
{
    private readonly IDbService _dbService;

    public CharactersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, [FromQuery] int titlesCount = 3)
    {
        var result = await _dbService.GetCharacterWithTitles(id, titlesCount);
        if (result is null)
            return NotFound();
        return Ok(result);
    }
    [HttpPost("{id:int}/backpack")]
    public async Task<IActionResult> AddToBackpack(int id, [FromBody] List<int> itemIds)
    {
        try
        {
            await _dbService.AddToBackpack(id, itemIds);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ConflictException e)
        {
            return BadRequest(e.Message);
        }
        return Created();
    }
}
