using Microsoft.AspNetCore.Mvc;
using GuestBook.Models;
using GuestBook.Repository;

namespace GuestBook.Controllers
{
    public class HomeController : Controller
    {
        IRepository repo;

        public HomeController(IRepository r)
        {
            repo = r;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await repo.GetAllMessages();
            string? userName = HttpContext.Session.GetString("UserName");
            int? userId = HttpContext.Session.GetInt32("UserId");

            ViewBag.UserName = userName;
            ViewBag.UserId = userId;
            ViewBag.IsGuest = HttpContext.Session.GetString("IsGuest") == "true";

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMessage(AddMessageViewModel model)
        {
            if (ModelState.IsValid)
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var message = new Message
                {
                    IdUser = userId.Value,
                    MessageText = model.MessageText,
                    MessageDate = DateTime.Now
                };

                await repo.CreateMessage(message);
                await repo.Save();

                return RedirectToAction("Index");
            }

            var messages = await repo.GetAllMessages();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");

            return View("Index", messages);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
