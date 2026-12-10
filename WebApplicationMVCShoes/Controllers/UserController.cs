using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;
using Microsoft.AspNetCore.Http; 

namespace WebApplicationMVCShoes.Controllers
{
    public class UserController : Controller
    {
        
        private readonly ShoesContext db;

        // конструктор контроллера с подключением БД 
        public UserController(ShoesContext context)
        {
            db = context;
        }

       
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

      
        [HttpPost]
        public IActionResult Index(string login)
        {
            // Проверка наличие пользователя с данным логином в БД
            var user = db.Users.FirstOrDefault(u => u.Login == login);

            
            if (user == null)
            {
                
                return Redirect($"/User/Registration?login={login}");
            }
            else
            {
                
                HttpContext.Session.SetString("UserFIO", $"{user.LastName} {user.FirstName} {user.MiddleName}");

                
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: метод вызова представления Registration (форма регистрации)
        [HttpGet]
        public IActionResult Registration(string login)
        {
            ViewBag.Message = "Пользователь не найден";
            ViewBag.User = new List<string> { login, "", "", "" };
            return View("Registration");
        }

        // POST: обработка вводимых данных при регистрации
        [HttpPost]
        public async Task<IActionResult> Registration(string login, string name, string surname, string patronymic)
        {
            // Проверка наличие пользователя с данным логином в БД
            var user = db.Users.FirstOrDefault(u => u.Login == login);

            if (user != null)
            {
               
                ViewBag.Message = "Такой пользователь уже существует!";
                ViewBag.User = new List<string> { login, name, surname, patronymic };
                return View("Registration");
            }
            else
            {
               
                User userNew = new User()
                {
                    Login = login,
                    FirstName = name,
                    LastName = surname,
                    MiddleName = patronymic,
                    RoleId = 3
                };

                db.Users.Add(userNew);
                await db.SaveChangesAsync();

              
                HttpContext.Session.SetString("UserFIO", $"{surname} {name} {patronymic}");

                
                return RedirectToAction("Index", "Home");
            }
        }
    }
}