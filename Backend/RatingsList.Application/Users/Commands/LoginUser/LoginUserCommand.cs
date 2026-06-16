using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Application.Users.Commands.LoginUser
{
    // The command returns a string (the generated JWT token)
    public record LoginUserCommand(string Email, string Password) : IRequest<string>;
}
