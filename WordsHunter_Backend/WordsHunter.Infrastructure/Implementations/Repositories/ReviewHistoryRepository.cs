using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordsHunter.Application.Interfaces.Repositories;
using WordsHunter.Domain.Entities;
using WordsHunter.Infrastructure.Implementations.Persistence;
using WordsHunter.Infrastructure.Implementations.Repositories;

namespace WordsHunter.Infrastructure.Implementations.Repositories
{
    public class ReviewHistoryRepository : RepositoryBase<ReviewHistory>, IReviewHistoryRepository
    {
        public ReviewHistoryRepository(AppDbContext context) : base(context) { }

    }
}
