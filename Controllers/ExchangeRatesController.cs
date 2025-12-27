using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartEnvironment.Domain.Models;
using SmartEnvironment.Services.DTOs;
using SmartEnvironment.Services.Interfaces;

namespace SmartEnvironment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 EXIGE TOKEN
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;

        public ExchangeRatesController(IExchangeRateService exchangeRateService)
        {
            _exchangeRateService = exchangeRateService;
        }

        // GET: api/ExchangeRates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExchangeRate>>> GetExchangeRates()
        {
            var rates = await _exchangeRateService.GetAllRatesAsync();
            return Ok(rates);
        }

        // GET: api/ExchangeRates/latest?base=EUR&target=USD
        [HttpGet("latest")]
        [AllowAnonymous] // 🔓 público (API externa)
        public async Task<ActionResult<ExchangeRate>> GetLatestExternalRate(
            string @base,
            string target)
        {
            if (string.IsNullOrEmpty(@base) || string.IsNullOrEmpty(target))
                return BadRequest("Os códigos de moeda são obrigatórios.");

            var rate = await _exchangeRateService.GetLatestExternalRateAsync(@base, target);
            return Ok(rate);
        }

        // GET: api/ExchangeRates/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ExchangeRate>> GetExchangeRate(int id)
        {
            var rate = await _exchangeRateService.GetRateByIdAsync(id);
            if (rate == null)
                return NotFound();

            return Ok(rate);
        }

        // POST: api/ExchangeRates
        [HttpPost]
        public async Task<ActionResult<ExchangeRate>> PostExchangeRate(
            ExchangeRateCreateDto rateDto)
        {
            var newRate = await _exchangeRateService.AddRateAsync(rateDto);
            return CreatedAtAction(nameof(GetExchangeRate),
                new { id = newRate.Id }, newRate);
        }

        // PUT: api/ExchangeRates/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExchangeRate(
            int id,
            ExchangeRateCreateDto rateDto)
        {
            var updated = await _exchangeRateService.UpdateRateAsync(id, rateDto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/ExchangeRates/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExchangeRate(int id)
        {
            var deleted = await _exchangeRateService.DeleteRateAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
