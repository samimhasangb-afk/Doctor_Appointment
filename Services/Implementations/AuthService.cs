using System.Security.Claims;
using HosceDoctor_Appointment.Data;
using HosceDoctor_Appointment.Models.DTOs.Auth;
using HosceDoctor_Appointment.Models.Entities;
using HosceDoctor_Appointment.Services.Interfaces;
using HosceDoctor_Appointment.Helpers;
using Microsoft.EntityFrameworkCore;

namespace HosceDoctor_Appointment.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public AuthService(ApplicationDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == loginDto.Username && u.IsActive);

            if (user == null || !PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid username or password");
            }

            var token = _jwtHelper.GenerateToken(user);

            return new TokenResponseDto
            {
                Token = token,
                RefreshToken = Guid.NewGuid().ToString(),
                ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(60)),
                User = new UserInfoDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role
                }
            };
        }

        public async Task<TokenResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // Check if user exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == registerDto.Username || u.Email == registerDto.Email);

            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this username or email already exists");
            }

            // Create user
            var user = new User
            {
                Email = registerDto.Email,
                Username = registerDto.Username,
                PasswordHash = PasswordHelper.HashPassword(registerDto.Password),
                Role = registerDto.Role,
                FullName = registerDto.FullName,
                PhoneNumber = registerDto.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Create doctor or patient profile
                if (registerDto.Role == Constants.Roles.Doctor)
                {
                    var doctor = new Doctor
                    {
                        UserId = user.Id,
                        Specialization = registerDto.Specialization ?? "General",
                        Qualifications = registerDto.Qualifications ?? string.Empty,
                        Experience = registerDto.Experience ?? string.Empty,
                        ClinicAddress = registerDto.ClinicAddress ?? string.Empty,
                        ConsultationFee = registerDto.ConsultationFee ?? "0",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Doctors.Add(doctor);
                }
                else if (registerDto.Role == Constants.Roles.Patient)
                {
                    var patient = new Patient
                    {
                        UserId = user.Id,
                        DateOfBirth = registerDto.DateOfBirth ?? DateTime.UtcNow,
                        Gender = registerDto.Gender ?? "Not Specified",
                        Address = registerDto.Address ?? string.Empty,
                        BloodGroup = registerDto.BloodGroup ?? "Unknown",
                        MedicalHistory = "No medical history provided",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Patients.Add(patient);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Generate token
                var token = _jwtHelper.GenerateToken(user);

                return new TokenResponseDto
                {
                    Token = token,
                    RefreshToken = Guid.NewGuid().ToString(),
                    ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(60)),
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        FullName = user.FullName,
                        Role = user.Role
                    }
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            // In JWT, logout is handled client-side
            // But we can implement token blacklisting if needed
            return await Task.FromResult(true);
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            return user;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid old password");
            }

            user.PasswordHash = PasswordHelper.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                _jwtHelper.ValidateToken(token);
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }
    }
}