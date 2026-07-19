using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HouseRentApp.Models;
using HouseRentApp.Data;
using HouseRentApp.Dtos;

[Route("api/[controller]")]
[ApiController]
public class HouseEntitiesController : ControllerBase
{
    private readonly IHouseRepository _houseRepository;

    public HouseEntitiesController(IHouseRepository houseRepository)
    {
        _houseRepository = houseRepository;
    }

    // GET: api/HouseEntity
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<HouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<HouseDto>>> GetHouseEntities()
    {
        //return await _context.Houses.Select(h=> new HouseDto(h.Id,h.Address,h.Address, h.Price)).ToListAsync();
        var houses = await _houseRepository.GetAll();

        if (houses == null || !houses.Any())
            return NoContent();                          // 204 - No data found

        return Ok(houses);                           // 200 - Success

    }

    //GET: api/HouseEntity/5
    [HttpGet("{id:int}", Name = "GetHouseById")]
    [ProducesResponseType(typeof(HouseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HouseDetailDto>> GetHouseEntity(int id)
    {
        if (id <= 0)
            return BadRequest($"Invalid Id {id} provided.");  // 400 - Bad input

        var house = await _houseRepository.Get(id);

        if (house == null)
            return NotFound($"House with Id {id} not found."); // 404 - Not found

        return Ok(house);                                // 200 - Success
    }

    // POST: api/HouseEntity
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    //[HttpPost]
    //public async Task<ActionResult<HouseEntity>> PostHouseEntity(HouseDetailDto housedto)
    //{
    //    //_context.Houses.Add(houseentity);
    //    //await _context.SaveChangesAsync();
    //    var newHouse = _houseRepository.Add(housedto);
    //    return CreatedAtAction("GetHouseEntity", new { id = housedto.Id }, housedto);

    //}

    // POST: api/HouseEntity
    // POST: api/HouseEntity
    [HttpPost]
    [ProducesResponseType(typeof(HouseDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HouseDetailDto>> PostHouseEntity(HouseDetailDto housedto)
    {
       
            // Validate incoming DTO
            if (housedto == null)
                return BadRequest("House data cannot be null.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate required fields
            if (string.IsNullOrWhiteSpace(housedto.Address))
                return BadRequest("House address is required.");

            if (string.IsNullOrWhiteSpace(housedto.Country))
                return BadRequest("House country is required.");

            if (housedto.Price <= 0)
                return BadRequest("House price must be greater than zero.");

            // Delegate to Repository
            var newHouse = await _houseRepository.Add(housedto);

            if (newHouse == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                                 "An error occurred while creating the house.");

            // Return 201 Created with location header
            return CreatedAtRoute( "GetHouseById",
                                     // Action name
                new { id = newHouse.Id },                   // Route values
                newHouse);
        // Response body
       
    }




    // PUT: api/HouseEntity/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754

    // PUT: api/HouseEntity/5
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(HouseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutHouseEntity(int? id, HouseDetailDto housedto)
    {
        // Validate ID match
        if (id < 0 )
            return BadRequest($"Invalid Id {id} provided.");
                if (id != housedto.Id)
            return BadRequest($"Id {id} does not match the house Id {housedto.Id}.");
        
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Delegate to repository — no DbContext here!
        var updatedHouse = await _houseRepository.Update(housedto);

        // Handle not found
        if (updatedHouse == null)
            return NotFound($"House with Id {id} was not found.");

        return Ok(updatedHouse);                         // Return updated record
    }

    // DELETE: api/HouseEntity/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteHouseEntity(int? id)
    {
        // Validate Id
        if (id == null || id <= 0)
            return BadRequest($"Invalid Id {id} provided.");

        // Delegate to Repository
        var isDeleted = await _houseRepository.Delete(id.Value);

        // Handle not found
        if (!isDeleted)
            return NotFound($"House with Id {id} was not found.");

        // Return 204 No Content on success
        return NoContent();
    }



    // DELETE: api/HouseEntity/5
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteHouseEntity(int? id)
    //{
    //    var houseentity = await _context.Houses.FindAsync(id);
    //    if (houseentity == null)
    //    {
    //        return NotFound();
    //    }

    //    _context.Houses.Remove(houseentity);
    //    await _context.SaveChangesAsync();

    //    return NoContent();
    //}

    //private bool HouseEntityExists(int? id)
    //{
    //    return _context.Houses.Any(e => e.Id == id);
    //}
}
