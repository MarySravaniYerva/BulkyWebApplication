using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Repository
{
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        private readonly BulkyAppDbContext _dbContext;
        public CompanyRepository(BulkyAppDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }        

        public void Update(Company company)
        {
            _dbContext.Update(company);
        }
    }
}
