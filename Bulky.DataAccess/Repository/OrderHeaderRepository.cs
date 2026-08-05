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
    public class OrderHeaderRepository : Repository<OrderHeader>, IOrderHeaderRepository
    {
        private readonly BulkyAppDbContext _dbContext;
        public OrderHeaderRepository(BulkyAppDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        } 
        public void Update(OrderHeader orderHeader)
        {
            _dbContext.Update(orderHeader);
        }
        public void UpdateStatus(int id, string orderStatus, string? paymentStatus = null)
        {
            var orderHeaderFromDB = _dbContext.OrderHeaders.FirstOrDefault(x => x.OrderHeaderId == id);
            if(orderHeaderFromDB != null)
            {
                orderHeaderFromDB.OrderStatus = orderStatus;
                if(!string.IsNullOrEmpty(paymentStatus))
                {
                    orderHeaderFromDB.PaymentStatus = paymentStatus;
                }
            }
        }
        public void UpdateStripePaymentId(int id, string sessionId, string paymentIntentId)
        {
            var orderHeaderFromDB = _dbContext.OrderHeaders.FirstOrDefault(x => x.OrderHeaderId == id);
            if (orderHeaderFromDB != null)
            {
                if (!string.IsNullOrWhiteSpace(sessionId))
                {
                    orderHeaderFromDB.SessionId = sessionId;
                }
                if (!string.IsNullOrWhiteSpace(paymentIntentId))
                {
                    orderHeaderFromDB.PaymentIntentId = paymentIntentId;
                    orderHeaderFromDB.PaymentDate = DateTime.Now;
                }
            }
        }
    }
}
