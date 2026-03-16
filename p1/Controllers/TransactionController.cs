using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project1MVC.DTOs;
using project1MVC.Managers;
using System.Security.Claims;

namespace project1MVC.Controllers
{
    [Authorize]
    public class TransactionController (
        ServiceManager _serviceManager,
        TransactionManager _transactionManager
        ):Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ServiceByType(string typeService)
        { // TODO: change userId
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var services = _serviceManager.GetByType(int.Parse(userId), typeService);
            return Ok(services);

        }
        [HttpPost]
        public IActionResult New([FromBody] TransactionDTO modelDto)
        {
            //todo: change userId
            var userID = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            modelDto.UserId = int.Parse(userID);
            var response = _transactionManager.New(modelDto);
            return Ok(response);
        }
        public IActionResult History()
        {
            return View();
        }


        [HttpGet]
        public IActionResult HistoryTransaction(DateOnly startDate, DateOnly EndDate)
        {
            //todo:change userId
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var list=_transactionManager.GetHistory(startDate, EndDate,int.Parse(userId));
            return Ok(new { data = list });
        }
    }
}
