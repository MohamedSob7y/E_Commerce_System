using AutoMapper;
using E_Commerce.Domain.Constracts;
using E_Commerce.Domain.Entityes;
using E_Commerce.Domain.Entityes.Basket_Module;
using E_Commerce.Domain.Entityes.OrderModule;
using E_Commerce.Services.Abstraction;
using E_Commerce.Services.Specifications.OrderSpecification;
using E_Commerce.Shared.Common_Responses;
using E_Commerce.Shared.DTOS.BasketDTO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Forwarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = E_Commerce.Domain.Entityes.Product;

namespace E_Commerce.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUniteofWork _uniteofWork;
        private readonly IConfiguration _configuration;

        public PaymentService(IUniteofWork uniteofWork,
            IBasketRepository basketRepository,
            IConfiguration configuration,
           IMapper mapper)
        {
            _uniteofWork = uniteofWork;
            _BasketRepository = basketRepository;
            _configuration = configuration;
            _Mapper = mapper;
        }

        public IBasketRepository _BasketRepository { get; }
        public IMapper _Mapper { get; }

        public async Task<Result<BasketDTO>> CreateOrUpdatePaymentAsync(string basketId)
        {
            var key = _configuration["Stripe:SKey"];
            if (key is null)
                return Error.Failure("Fail To Obtain Stripe Secret Key Value");
            StripeConfiguration.ApiKey = key;
            //1: Get Basket From DB by id
            var basket = await _BasketRepository.GetBasketAsync(basketId);
            if (basket is null)
                return Error.NotFound("Basket Not Found");
            //2: Validate For DeliveryMethod in Basket 
            if (basket.DeliveryMethodId is null)
                return Error.Validation("DeliveryMethod is Not Selected in the Basket");
            //3: Retrive Delivery Method details from DB
            var method = await _uniteofWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value);
            if (method is null)
                return Error.NotFound("Delivery Method Not Found");

            basket.ShippingPrice = method.Price;
            //4: Calculate Total Amount 
            foreach (var items in basket.Items)
            {
                var product = await _uniteofWork.GetRepository<Product, int>()
                    .GetByIdAsync(items.Id);
                if (product is null)
                    return Error.NotFound("ProductItem is Not Found");

                items.Price = product.Price;
                items.ProductName = product.Name;
                items.PictureUrl = product.PictureURL;

            }

            long Amount = (long)basket.Items.Sum(T => T.Quantity * T.Price) * 100;
            //Create or Update Payment Intent With Stripe Api

            var stripeservice = new PaymentIntentService();//create object from Payment Stripe To Opent Connection
            //if Basket.PaymentintentId is null => Create
            if (basket.PaymentIntentId is null)//Create Payment Intent
            {
                #region Integeration With External Service
                //Integeration With External Service => Download Package Stripe هتدينى class as DLL 
                //When Open Connetion With Stripe Make in Main class object from with class اللى نزلى من الPackage of Stripe => عشان اعمل Use Service inside object اللى انا عامله كل دا عشان اعمل create  Payment Intent 
                #endregion


                var options = new PaymentIntentCreateOptions()
                {
                    Amount = Amount,
                    Currency = "USD",
                    //PaymentMethodTypes = ["card"]
                    AllowedPaymentMethodTypes = ["card"]
                };
                //Make Validation عشان تعرف ان اللى بيستخدمها عامل Account عليها وعنده Key منها 
                var paymentintent = await stripeservice.CreateAsync(options);
                basket.PaymentIntentId = paymentintent.Id;
                basket.ClientSecret = paymentintent.ClientSecret;

            }
            else//Update Payment Intent
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = Amount,
                };
                await stripeservice.UpdateAsync(basket.PaymentIntentId, options);
            }
            //of Basket.Paymentintent is not null=> Update
            await _BasketRepository.CreateorUpdateBasketAsync(basket);
            //return To Frontend
            return _Mapper.Map<CustomerBasket, BasketDTO>(basket);

        }

        //this Service For Make Endpiont Webhook In Payment 
        public async Task UpdateOrderPaymentStatus(string request, string stripeSignature)
        {
            var endpiontSecret = _configuration["Stripe:EndpiontSecret"];
            var stripeEvent = EventUtility.ConstructEvent(request, stripeSignature, endpiontSecret);
            var paymentintent = stripeEvent.Data.Object as PaymentIntent;
            var order = await _uniteofWork.GetRepository<Order, Guid>()
                   .GetByIdAsync(new OrderWithPaymentIntentSpecification(paymentintent!.Id));
            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                order.Status = OrderStatus.PatmentReceived;
                _uniteofWork.GetRepository<Order, Guid>()
                    .Update(order);
                await _uniteofWork.SaveChangesAsync();
            }
            else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
            {
                order.Status = OrderStatus.PatmentRFailed;
                _uniteofWork.GetRepository<Order, Guid>()
                    .Update(order);
                await _uniteofWork.SaveChangesAsync();

            }
            else
            {
                Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
            }

        }
    }
}
