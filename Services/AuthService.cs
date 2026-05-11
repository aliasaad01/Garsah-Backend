using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class AuthService:IAuthService
    {

        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            // 1. التحقق إذا البريد موجود مسبقاً
            bool emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailExists)
                return "Email already exists";

            // 2. تشفير كلمة المرور
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // 3. إنشاء كائن User جديد
            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Password = passwordHash,
                Phone = dto.Phone,
                Created_at = DateTime.Now,
                Role = "User"
            };

            // 4. حفظ في قاعدة البيانات
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "Registration successful";
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            // 1. البحث عن المستخدم بواسطة البريد الإلكتروني
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                throw new Exception("Invalid email or password");

            // 2. التحقق من كلمة المرور
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!isPasswordValid)
                throw new Exception("Invalid email or password");

            // 3. توليد JWT Token
            var token = GenerateJwtToken(user);

            // 4. إرجاع البيانات مع التوكن
            return new AuthResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        //  توليد التوكن (خاص داخل الخدمة)
        private string GenerateJwtToken(User user)
        {
            // قراءة الإعدادات من appsettings.json
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60");

            // مفتاح التشفير
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // المعلومات التي نضعها داخل التوكن (Claims)
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            // إنشاء التوكن
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            // كتابة التوكن على شكل نص
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
