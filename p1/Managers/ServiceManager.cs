using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using project1MVC.Context;
using project1MVC.Models;
using project1MVC.Models.Entities;
using System.Reflection;

namespace project1MVC.Managers
{
    public class ServiceManager(AppDbContext _dbContext)
    {
        public List<ServiceVM> GetAll(int userId)
        {

            var list = _dbContext.Services
                .Where(item => item.UserId == userId)
               .Select(item => new ServiceVM
               {
                   ServiceId = item.ServiceId,
                   UserId = item.UserId,
                   Name = item.Name,
                   Type = item.Type
               })
                .ToList();
            return list;

        }
        //metodo para guardar una nueva entidad
        public int New(ServiceVM viewModel)
        {
            var entity = new Service
            {
                Name = viewModel.Name,
                Type = viewModel.Type,
                UserId = viewModel.UserId,
            };
            _dbContext.Services.Add(entity);
            var rowsAfected = _dbContext.SaveChanges();
            return rowsAfected;
        }

        public ServiceVM GetById(int id)
        {
            var entity = _dbContext.Services.Find(id);
            var model = new ServiceVM
            {
                ServiceId = id,
                Name = entity.Name,
                Type = entity.Type,
            };
            return model;
        }
        public int Edit(ServiceVM model)
        {
            var entity = _dbContext.Services.Find(model.ServiceId);

            entity.Name = model.Name;
            entity.Type = model.Type;

            _dbContext.Services.Update(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }


        public int Delete(int id)
        {
            var entity = _dbContext.Services.Find(id);
            _dbContext.Services.Remove(entity);
            var affected_rows = _dbContext.SaveChanges();

            return affected_rows;
        }
        public List<ServiceVM> GetByType(int userId, string type)
        {
            var list = _dbContext.Services
                .Where(item => item.UserId == userId &&
                item.Type == type)
                .Select(item => new ServiceVM
                {
                    ServiceId = item.ServiceId,
                    Name = item.Name,
                }).ToList();
            return list;
        }
    }
}