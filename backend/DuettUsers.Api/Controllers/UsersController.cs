using System.Security.Claims;
using DuettUsers.Api.Data;
using DuettUsers.Api.Dtos;
using DuettUsers.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DuettUsers.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UsersController(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher) : ControllerBase
{
    [Authorize(Roles = nameof(UserRole.Administrator))]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> List()
    {
        var users = await context.Users
            .OrderBy(user => user.Name)
            .Select(user => new UserResponse(
                user.Id, user.Name, user.Email, user.Cpf, user.Role.ToString()))
            .ToListAsync();

        return Ok(users);
    }

    [Authorize(Roles = nameof(UserRole.Administrator))]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (id == currentUserId)
            return BadRequest(new { message = "Você não pode excluir sua própria conta." });

        var user = await context.Users.FindAsync(id);
        if (user is null) return NotFound(new { message = "Usuário não encontrado." });

        context.Users.Remove(user);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await context.Users.FindAsync(userId);
        if (user is null) return NotFound();

        var result = passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.CurrentPassword);
        if (result == PasswordVerificationResult.Failed)
            return BadRequest(new { message = "Senha atual incorreta." });

        if (request.CurrentPassword == request.NewPassword)
            return BadRequest(new { message = "A nova senha deve ser diferente da atual." });

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
