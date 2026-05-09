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
    public class WordDetailRepository : RepositoryBase<WordDetail>
        , IWordDetailRepository
    {
        public WordDetailRepository(AppDbContext context) : base(context) { }
    }
}
