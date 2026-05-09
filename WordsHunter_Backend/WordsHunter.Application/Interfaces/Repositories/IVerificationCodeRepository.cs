using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Domain.Entities;
using WordsHunter.Domain.Repositories;

namespace WordsHunter.Application.Interfaces.Repositories
{
    public interface IVerificationCodeRepository : IRepositoryBase<VerificationCode>
    {
    }
}
