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
    public class ShoppingCartRepository : Repository<ShoppingCart>, IShoppingCartRepository
    {
        private readonly BulkyAppDbContext _dbContext;
        public ShoppingCartRepository(BulkyAppDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }        
        public void Update(ShoppingCart shoppingCart)
        {
            _dbContext.Update(shoppingCart);
        }
    }
}
