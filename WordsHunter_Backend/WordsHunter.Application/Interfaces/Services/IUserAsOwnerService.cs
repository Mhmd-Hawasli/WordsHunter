using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Common;
using WordsHunter.Application.Common.Requests;
using WordsHunter.Application.DTOs.UserDto.User;
using WordsHunter.Domain.Common;

namespace WordsHunter.Application.Interfaces.Services
{
    public interface IUserAsOwnerService
    {
        Task<ApiResponse<IEnumerable<UsersResponse>>> GetAllUserAsync(QueryParameters query);
        Task<ApiResponse<IEnumerable<UsersWithSoftDeleteResponse>>> GetAllUserWithSoftDeleteAsync(QueryParameters query);
        Task<ApiResponse<object>> ChangeStatusAsync(int id, ChangeStatusQuery query);
        Task<ApiResponse<object>> DeleteUserAsync(int id);

    }
}
