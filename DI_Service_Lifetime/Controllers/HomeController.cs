using DI_Service_Lifetime.Models;
using DI_Service_Lifetime.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace DI_Service_Lifetime.Controllers
{
    public class HomeController : Controller
    {
        private readonly IScopedGuidServcie _scoped1;
        private readonly IScopedGuidServcie _scoped2;
        private readonly ITransientGuidServices _transient1;
        private readonly ITransientGuidServices _transient2;
        private readonly ISingletonGuidService _singleton1;
        private readonly ISingletonGuidService _singleton2;

        public HomeController(IScopedGuidServcie scoped1,IScopedGuidServcie scoped2,ITransientGuidServices transient1, ITransientGuidServices transient2, ISingletonGuidService singleton1, ISingletonGuidService singleton2 )
        {
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _transient1 = transient1;
            _transient2 = transient2;   
            _singleton1 = singleton1;
            _singleton2 = singleton2;        
        }

        public IActionResult Index()
        {
            StringBuilder messages = new StringBuilder();
            messages.Append($"Transient 1 :{_transient1.GetGuid()} \n");
            messages.Append($"Transient 2 :{_transient2.GetGuid()} \n\n\n");
            messages.Append($"Scoped 1 :{_scoped1.GetGuid()} \n");
            messages.Append($"Scoped 2 :{_scoped2.GetGuid()} \n\n\n");
            messages.Append($"Singeleton 1 :{_singleton1.GetGuid()} \n");
            messages.Append($"Singeleton 2 :{_singleton2.GetGuid()} \n\n\n");
            return Ok(messages.ToString());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
