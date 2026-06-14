using MediatR;
using RatingsList.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RatingsList.Application.Common.Interfaces;


namespace RatingsList.Application.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public RegisterUserCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Хешуємо пароль за допомогою BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 2. Створюємо сутність користувача
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash
            };

            // 3. Зберігаємо в базу даних
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            // Повертаємо згенерований ID
            return user.Id;
        }
    }
}
