//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace E_Commerce.Shared.DTOS.BasketDTO
//{
//    public record BasketDTO(string Id, ICollection<BasketItemDto> Items);
//   //this DTO From Type Record Not Class => ليه عشان When Creating Object From This Type Call Record الValue اللى جواه هتكون Immutable يعنى مش هتقدر تعدل عليها بمجرد ماخدت اول Set ليها
//   //عشان كدة عملتها Record من نوع  
//}

namespace E_Commerce.Shared.DTOS.BasketDTO
{
    public class BasketDTO
    {
        public string Id { get; set; } = default!;

        public ICollection<BasketItemDto> Items { get; set; } = [];
        //Make Change This DTo Chanage From Record To Class عادى عشان انا هبعتله للBackend for Payment فباتالى فى الاول بتكون Null then محتاج اعملها Seeting عشان كدة مش هينفع تكون Record لانها مش هتكون immutable لان فى الاول Basket بيكون بصفر بعدها بيزيد عدد الOrders جواه فلازم مع Change With Payment Module اغيرها تبقى class عادى 

        public int? DeliveryMethodId { get; set; }
        public decimal ShippingPrice { get; set; }
        public string? PaymentIntentId {  get; set; }
        public string? ClientSecret { get; set; }
    }
}
