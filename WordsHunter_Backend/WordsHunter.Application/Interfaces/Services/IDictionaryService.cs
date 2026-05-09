using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Common;
using WordsHunter.Application.DTOs.DictionaryDto;

namespace WordsHunter.Application.Interfaces.Services
{
    public interface IDictionaryService
    {
        Task<ApiResponse<DictionaryResponse>> AddDictionaryAsync(DictionaryRequest request, int userId);
        Task<ApiResponse<DictionaryResponse>> UpdateDictionaryAsync(DictionaryRequest request, int userId);
        Task<ApiResponse<object>> DeleteDictionaryAsync(int dictionaryId, int userId);
        Task<ApiResponse<DictionaryResponse>> GetDictionaryByIdAsync(int dictionaryId);
        Task<ApiResponse<ICollection<DictionaryResponse>>> GetAllDictionariesByUserAsync(int userId);
    }
}
