using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using practiceapi.Data;
using practiceapi.Models;
using practiceapi.Models.DTO;

namespace practiceapi.Controllers
{
    [Authorize]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiversion}/Practiceapiv2")]
    [ApiController]
    public class Practiceapiv2Controller : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public Practiceapiv2Controller(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult GetHotelsV2(
        string? name = null,
        string? city = null,
        string sortBy = "Name",
        string sortOrder = "asc",
        int page = 1,
        int pageSize = 5)
        {
            var query = _db.Hotels.AsQueryable();


            if (!string.IsNullOrEmpty(name))
                query = query.Where(v => v.Name.Contains(name));

            if (!string.IsNullOrEmpty(city))
                query = query.Where(v => v.City.Contains(city));


            query = (sortBy.ToLower(), sortOrder.ToLower()) switch
            {
                ("name", "desc") => query.OrderByDescending(v => v.Name),
                ("city", "asc") => query.OrderBy(v => v.City),
                ("city", "desc") => query.OrderByDescending(v => v.City),
                _ => query.OrderBy(v => v.Name) // default sort
            };


            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var villas = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Data = villas
            };

            return Ok(result);
        }

        [HttpGet("{id:int}", Name = "GetHotelV2")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<HotelDto> GetHotel(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }

            var hotel = _db.Hotels.FirstOrDefault(u => u.Id == id);

            if (hotel == null)
            {
                return NotFound();
            }

            var dto = new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                Description = hotel.Description,
                Address = hotel.Address,
                City = hotel.City
            };

            return Ok(dto);
        }

        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<HotelDto> CreateHotel([FromBody] HotelDto hotelDto)
        {
            if (hotelDto == null) { return BadRequest(); }
            ;

            if (_db.Hotels.Any(u => u.Name.ToLower() == hotelDto.Name.ToLower()))
            {
                ModelState.AddModelError("CustomError", "Hotel already exists!");
                return BadRequest(ModelState);
            }

            Hotel hotel = new()
            {
                Name = hotelDto.Name,
                Description = hotelDto.Description,
                Address = hotelDto.Address,
                City = hotelDto.City
            };

            _db.Hotels.Add(hotel);
            _db.SaveChanges();

            hotelDto.Id = hotel.Id;

            return CreatedAtRoute("GetHotelV2", new { id = hotel.Id }, hotelDto);
        }

        [HttpPut()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<HotelDto> UpdateHotel(int id, [FromBody] HotelDto hotelDto)
        {
            {
                if (hotelDto == null || id != hotelDto.Id) return BadRequest();

                var hotel = _db.Hotels.FirstOrDefault(u => u.Id == id);
                if (hotel == null) return NotFound();

                hotel.Name = hotelDto.Name;
                hotel.Description = hotelDto.Description;
                hotel.Address = hotelDto.Address;
                hotel.City = hotelDto.City;

                _db.Hotels.Update(hotel);
                _db.SaveChanges();

                return NoContent();
            }
        }


        [HttpPatch("{id:int}", Name = "UpdatePartialHotelV2")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdatePartialHotel(int id, JsonPatchDocument<HotelDto> patchDTO)
        {
            if (patchDTO == null || id <= 0) return BadRequest();

            var hotel = _db.Hotels.FirstOrDefault(u => u.Id == id);
            if (hotel == null) return NotFound();

            var hotelDTO = new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                Description = hotel.Description,
                Address = hotel.Address,
                City = hotel.City
            };

            patchDTO.ApplyTo(hotelDTO, ModelState);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            hotel.Id = hotelDTO.Id;
            hotel.Name = hotelDTO.Name;
            hotel.Address = hotelDTO.Address;
            hotel.Description = hotelDTO.Description;
            hotel.City = hotelDTO.City;

            _db.Hotels.Update(hotel);
            _db.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id:int}", Name = "DeleteHotelV2")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteHotel(int id)
        {
            if (id <= 0) return BadRequest();

            var hotel = _db.Hotels.FirstOrDefault(u => u.Id == id);
            if (hotel == null) return NotFound();

            _db.Hotels.Remove(hotel);
            _db.SaveChanges();

            return NoContent();
        }
    }
}
