using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using project1MVC.Context;
using project1MVC.Managers;
using project1MVC.Models;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace project1MVC.Controllers
{
    [Authorize]
    public class ServiceController(ServiceManager _serviceManager) : Controller
    {
        public IActionResult Index()
        {
            //todo: change userid
           var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var list = _serviceManager.GetAll(int.Parse(userId));

            return View(list);
        }
        [HttpGet]
        public IActionResult New()
        {
            return View();
        }
        [HttpPost]
        public IActionResult New(ServiceVM model)
        {
            if (!ModelState.IsValid) return View(model);
            {

                //todo: change userid
                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
                model.UserId = int.Parse(userId);
                var response = _serviceManager.New(model);
                if (response == 1) return RedirectToAction("index");
                ViewBag.message = "Error";
                return View();
            }
        }

            [HttpGet]

            public IActionResult Edit(int id)
            {
                var model = _serviceManager.GetById(id);

                return View(model);
            }
            [HttpPost]

            public IActionResult Edit(ServiceVM model)
            {
                if (!ModelState.IsValid) return View(model);

                var response = _serviceManager.Edit(model);
                if (response == 1) return RedirectToAction("index");

                    ViewBag.message = "Error";
                return View(model);
            }

        public IActionResult Delete(int id)
        {
            var response= _serviceManager.Delete(id);

            return RedirectToAction("index");
        }
    }

    }
