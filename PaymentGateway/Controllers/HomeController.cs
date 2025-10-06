using Microsoft.AspNetCore.Mvc;
using Parbad;
using Parbad.AspNetCore;

namespace PaymentGateway.Controllers
{
    public class HomeController : Controller
    {
        private readonly IOnlinePayment _onlinePayment;

        public HomeController(IOnlinePayment onlinePayment)
        {
            _onlinePayment=onlinePayment;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("PaymentOrder")]
        public async Task<IActionResult> PaymentOrder()
        {
            var callBack = Url.Action("Verify" , "Home" , null , Request.Scheme);

            /*
            // Using ZarinPal Gateway

            var result = await _onlinePayment.RequestAsync(invoice =>
            {
                invoice.UseZarinPal().SetAmount(20000)
                    .SetCallbackUrl(callBack)
                    .SetGateway("ZarinPal")
                    .SetZarinPalData("توضیحات");
            });

            if(result.IsSucceed)
            {
                return result.GatewayTransporter.TransportToGateway();
            }
            return Redirect("/");
            */

            // Using ParbadVirtual Gateway for testing purposes
            var result = await _onlinePayment.RequestAsync("ParbadVirtual" , 123 , 20000 , callBack);

            if(result.IsSucceed)
            {
                return result.GatewayTransporter.TransportToGateway();
            }
            return Redirect("/");
        }


        public async Task<IActionResult> Verify()
        {
            var invoice = await _onlinePayment.FetchAsync();

            if(invoice==null)
            {
                return Redirect("/");
            }

            var result = await _onlinePayment.VerifyAsync(invoice);

            if(result.IsSucceed)
            {
                return Redirect("/VerifyIsSuccess");
            }

            return Redirect("/VerifyIsNotSuccess");
        }

        [HttpGet("VerifyIsSuccess")]
        public async Task<IActionResult> VerifyIsSuccess()
        {
            return View();
        }

        [HttpGet("VerifyIsNotSuccess")]
        public async Task<IActionResult> VerifyIsNotSuccess()
        {
            return View();
        }

    }
}
