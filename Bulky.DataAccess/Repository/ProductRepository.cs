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
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly BulkyAppDbContext _dbContext;
        public ProductRepository(BulkyAppDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }        
        public void Update(Product product)
        {
            if (product != null)
            {
                var objFromDb = _dbContext.Products.FirstOrDefault(x => x.ProductId == product.ProductId);
                if (objFromDb != null)
                {
                    objFromDb.Title = product.Title;
                    objFromDb.ISBN = product.ISBN;
                    objFromDb.Description = product.Description;
                    objFromDb.Author = product.Author;
                    objFromDb.Price = product.Price;
                    objFromDb.Price50 = product.Price50;
                    objFromDb.Price100 = product.Price100;
                    objFromDb.ListPrice = product.ListPrice;
                    objFromDb.CategoryId = product.CategoryId;
                    if (product.ImageUrl != null)
                    {
                        objFromDb.ImageUrl = product.ImageUrl;
                    }
                }
            }

        }
    }
}
