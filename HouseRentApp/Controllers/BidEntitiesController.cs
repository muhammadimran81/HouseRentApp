using HouseRentApp.Dtos;
using HouseRentApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace HouseRentApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BidEntitiesController : Controller
    {
        private readonly IBidRepository _bidRepository;
        private readonly IHouseRepository _houseRepository;
        public BidEntitiesController(IBidRepository bidRepository, IHouseRepository houseRepository)
        {
            _bidRepository = bidRepository;
            _houseRepository = houseRepository;

        }
        //GET: api/HouseEntity/5
        [HttpGet("{id:int}", Name = "GetBidByHouseId")]
        [ProducesResponseType(typeof(HouseDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BidDto>>GetHouseBidEntity(int houseid)
        {
            var houseSingle = await _houseRepository.Get(houseid);

            if (houseid == null)
                return BadRequest($"Invalid Id {houseid} provided or house not exist.");  // 400 - Bad input

            var bid = await _bidRepository.Get(houseid);

            if (bid == null)
                return NotFound($"bid with Id {houseid} not found."); // 404 - Not found

            return Ok(bid);                               // 200 - Success
        }

        
        
        [HttpPost]
        [ProducesResponseType(typeof(BidDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BidDto>> PostBidEntity(BidDto dto, int houseId)
        {
            //validate house Id 
            if (dto.HouseId != houseId)
            {
                return BadRequest("An error of 400 occur");
            }           

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Bidder))
                return BadRequest("Bidder is required.");           

            if (dto.Amount <= 0)
                return BadRequest("Bid amount must be greater than zero.");

            // Delegate to Repository
            var newBid = await _bidRepository.Add(dto);

            if (newBid == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                                 "An error occurred while creating the house.");

            // Return 201 Created with location header
            return CreatedAtRoute("GetBidById",
                // Action name
                new { id = newBid.Id },                   // Route values
                newBid);
            // Response body

        }
    }
}
