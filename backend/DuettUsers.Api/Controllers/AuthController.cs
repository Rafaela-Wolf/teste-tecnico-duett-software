using DuettUsers.Api.Data;
using DuettUsers.Api.Dtos;
using DuettUsers.Api.Models;
using DuettUsers.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DuettUsers.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher,
    TokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var cpf = string.Concat(request.Cpf.Where(char.IsDigit));

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Nome inválido." });

        if (!IsValidCpf(cpf))
            return BadRequest(new { message = "CPF inválido." });

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return BadRequest(new { message = "Perfil deve ser User ou Administrator." });

        if (await context.Users.AnyAsync(user => user.Email == email))
            return Conflict(new { message = "E-mail já cadastrado." });

        if (await context.Users.AnyAsync(user => user.Cpf == cpf))
            return Conflict(new { message = "CPF já cadastrado." });

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Cpf = cpf,
            Role = role
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Created(string.Empty, ToResponse(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await context.Users.SingleOrDefaultAsync(user => user.Email == email);

        if (user is null || passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "E-mail ou senha incorretos." });

        return Ok(new LoginResponse(tokenService.Create(user), ToResponse(user)));
    }

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Name, user.Email, user.Cpf, user.Role.ToString());

    private static bool IsValidCpf(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false;

        var numbers = cpf.Select(character => character - '0').ToArray();
        for (var digit = 9; digit <= 10; digit++)
        {
            var sum = 0;
            for (var index = 0; index < digit; index++)
                sum += numbers[index] * (digit + 1 - index);

            var expected = sum % 11 < 2 ? 0 : 11 - sum % 11;
            if (numbers[digit] != expected) return false;
        }

        return true;
    }
}
