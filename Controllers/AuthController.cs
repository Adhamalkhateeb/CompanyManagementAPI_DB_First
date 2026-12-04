using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CompanyManagementAPI.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(CompanyContext db, IConfiguration config) : ControllerBase
{
    [AllowAnonymous, HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await db
            .Users.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Username == request.Username, ct);

        if (
            user is null
            || new PasswordHasher<User>().VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            ) == PasswordVerificationResult.Failed
        )
            return Unauthorized(new { message = "Invalid credentials" });

        var expires = DateTime.UtcNow.AddHours(1);
        var token = new JwtSecurityToken(
            config["Jwt:Issuer"],
            config["Jwt:Audience"],
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("unique_name", user.Username),
                new Claim("role", user.Role),
                new Claim("jti", Guid.NewGuid().ToString()),
            ],
            expires: expires,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                SecurityAlgorithms.HmacSha256
            )
        );

        return Ok(
            new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiresAt = expires,
                user = new
                {
                    user.Id,
                    user.Username,
                    user.Role,
                },
            }
        );
    }
}
