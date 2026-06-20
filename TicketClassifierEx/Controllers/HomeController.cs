using Microsoft.AspNetCore.Mvc;
using TicketClassifierEx.Services;
using TicketClassifierEx.ViewModels;

namespace TicketClassifierEx.Controllers
{
    public class HomeController : Controller
    {
        private readonly TicketClassificationService _service;

        public HomeController(TicketClassificationService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(new TicketViewModel());
        }

        [HttpPost]
        public IActionResult Index(TicketViewModel model)
        {
            model.Category =_service.Predict(model.Text);
            return View(model);
        }

    }
}
