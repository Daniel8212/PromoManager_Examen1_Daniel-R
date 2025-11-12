using Microsoft.AspNetCore.Mvc;
using PromoManager.Application.Handlers;
using PromoManager.Application.Requests;
using System.Threading.Tasks;

namespace PromoManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponsController : ControllerBase
    {
        private readonly CreateCouponCommandHandler _create;
        private readonly GetCouponsQueryHandler _list;
        private readonly GetCouponByCodeQueryHandler _getByCode;
        private readonly DeactivateCouponCommandHandler _deactivate;
        private readonly DeleteCouponCommandHandler _delete;
        private readonly ValidateCouponQueryHandler _validate;

        public CouponsController(
            CreateCouponCommandHandler create,
            GetCouponsQueryHandler list,
            GetCouponByCodeQueryHandler getByCode,
            DeactivateCouponCommandHandler deactivate,
            DeleteCouponCommandHandler delete,
            ValidateCouponQueryHandler validate)
        {
            _create = create;
            _list = list;
            _getByCode = getByCode;
            _deactivate = deactivate;
            _delete = delete;
            _validate = validate;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCouponRequest req)
        {
            try
            {
                var dto = await _create.Handle(req);
                return CreatedAtAction(nameof(GetByCode), new { code = dto.Code }, dto);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var result = await _list.Handle();
            return Ok(result);
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var dto = await _getByCode.Handle(code);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPost("{code}/deactivate")]
        public async Task<IActionResult> Deactivate(string code)
        {
            var (ok, msg) = await _deactivate.Handle(code);
            if (!ok) return BadRequest(new { message = msg });
            return Ok();
        }

        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            await _delete.Handle(code);
            return NoContent();
        }

        [HttpGet("{code}/validate")]
        public async Task<IActionResult> Validate(string code)
        {
            var (valid, reason) = await _validate.Handle(code);
            return Ok(new { valid, reason });
        }
    }
}
