using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Interfaces.Repositories;
using WordsHunter.Domain.Repositories;

namespace WordsHunter.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository UserRepository { get; }
        IUserTypeRepository UserTypeRepository { get; }
        IVerificationCodeRepository VerificationCodeRepository { get; }
        IUserSessionRepository UserSessionRepository { get; }
        IUserDictionaryRepository UserDictionaryRepository { get; }
        IWordRepository WordRepository { get; }
        IWordDetailRepository WordDetailRepository { get; }
        IReviewHistoryRepository ReviewHistoryRepository { get; }
        IWordConfidenceRepository WordConfidenceRepository { get; }

        //Method
        Task<int> CompleteAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
