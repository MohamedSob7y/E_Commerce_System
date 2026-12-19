using E_Commerce.Shared.Common_Responses;
using E_Commerce.Shared.DTOS.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Abstraction
{
    public interface IPaymentService
    {
        //دى شغالة Async لانها Integerated Service ودى من حالات استخدام الAsync
        Task<Result<BasketDTO>>CreateOrUpdatePaymentAsync(string basketId);
        Task UpdateOrderPaymentStatus(string request, string stripeSignature);
    }
}
