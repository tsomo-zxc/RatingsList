using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RatingsList.Application.Users.Commands.LoginUser;
using RatingsList.Application.Users.Commands.RegisterUser;
using RatingsList.Domain.Entities;
using RatingsList.Infrastructure.Persistence;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RatingsList.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateTestUser([FromBody] RegisterUserCommand command)
        {

            var userId = await _mediator.Send(command);

            return Ok(new { Id = userId, Message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            try
            {
                var token = await _mediator.Send(command);
                return Ok(new { Token = token });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Returns 401 Unauthorized if password or email is wrong
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [Authorize] // Цей атрибут закриває доступ без токена
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            // Оскільки користувач пройшов перевірку токена, ми можемо витягнути його дані прямо з токена!
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.FindFirstValue(ClaimTypes.Name);

            return Ok(new
            {
                Message = "You have access to this protected data!",
                UserId = userId,
                Username = username
            });
        }
    }
}
