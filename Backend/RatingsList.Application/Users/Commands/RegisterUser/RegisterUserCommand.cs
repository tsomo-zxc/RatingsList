using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Application.Users.Commands.RegisterUser
{
    public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<Guid>;
}
