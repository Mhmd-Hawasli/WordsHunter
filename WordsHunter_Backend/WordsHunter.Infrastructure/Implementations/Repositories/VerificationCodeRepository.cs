using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Interfaces.Repositories;
using WordsHunter.Domain.Entities;
using WordsHunter.Infrastructure.Implementations.Persistence;

namespace WordsHunter.Infrastructure.Implementations.Repositories
{
    public class VerificationCodeRepository : RepositoryBase<VerificationCode>, IVerificationCodeRepository
    {
        public VerificationCodeRepository(AppDbContext context) : base(context) { }
    }
}
