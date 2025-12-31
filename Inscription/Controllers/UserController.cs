using Inscription.Mappers;
using Inscription.Models;
using Inscription.Respositories;
using Inscription.ViewModels;
using Inscription.ViewModels.user;
using Microsoft.AspNetCore.Mvc;

namespace Inscription.Controllers
{
    public class UserController : Controller
    {
        IUserRespsitorycs repo;
        public UserController(IUserRespsitorycs repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }
            User user = UserMapper.ToModel(vm);
            UserRespsitory repo = new UserRespsitory();
            repo.Add(user);
            

            return RedirectToAction(nameof(Index));
        }
    }
}
