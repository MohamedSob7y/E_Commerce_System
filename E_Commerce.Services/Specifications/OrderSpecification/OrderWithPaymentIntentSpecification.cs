using E_Commerce.Domain.Entityes.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications.OrderSpecification
{
    public class OrderWithPaymentIntentSpecification:BaseSpecification<Order,Guid>
    {
        public OrderWithPaymentIntentSpecification(string paymentintentid)
            :base(o=>o.PaymentIntentId==paymentintentid)
        {
            
        }
    }
}
