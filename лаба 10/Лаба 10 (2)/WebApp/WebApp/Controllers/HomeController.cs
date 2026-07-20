using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{

    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public HomeController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            // отримуємо з БД всі об'єкти Book
            IEnumerable<Book> book = _dbContext.Book;
            // передаємо всі об'єкти в динамічну властивість Books y ViewBag
            ViewBag.Books = book;
            //повертаємо відображення
            return View();
        }
    }
}
