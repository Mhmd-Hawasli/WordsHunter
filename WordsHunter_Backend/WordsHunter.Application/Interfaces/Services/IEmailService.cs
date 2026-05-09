using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Domain.Entities;

namespace WordsHunter.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailVerificationCode(int userId, string email, string deviceId, CodeType codeType);
    }
}
