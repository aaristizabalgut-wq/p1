using project1MVC.Models.Entities;
//recoger informaccion del formulario 
namespace project1MVC.DTOs
{
    public class TransactionDTO
    {
        public int ServiceId { get; set; }
        public int UserId { get; set; }
        public string Comment { get; set; }
        public DateOnly Date { get; set; }
        public decimal TotalAmount { get; set; }

}

    }

