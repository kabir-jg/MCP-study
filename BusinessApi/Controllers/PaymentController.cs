using BusinessApi.DTOs.Payments;
using BusinessApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BusinessApi.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController :ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // Create a new Payment
    [HttpPost]
    public IActionResult Create([FromBody] PaymentRequest paymentRequest)
    {
        try
        {
            var createdPayment = _paymentService.Create(paymentRequest);
            return CreatedAtAction(nameof(GetById), new { id = createdPayment.Id }, createdPayment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    // Get Payment by ID
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var payment = _paymentService.GetById(id);
        return payment is null ? NotFound(new
        {
            message = $"Payment with ID {id} not found."
        }) : Ok(payment);
    }
}