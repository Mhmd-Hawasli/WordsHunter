using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Common;
using WordsHunter.Application.DTOs.UserDto.Auth;
using WordsHunter.Application.DTOs.UserDto.User;

namespace WordsHunter.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<ApiResponse<UserGetByIdResponse>> GetUserInfoAsync(int userId);
        Task<ApiResponse<object>> UpdateUserAsync(UpdateUserRequest request, int userId);
        Task<ApiResponse<object>> DeactivateUserAsync(int userId);
    }
}
