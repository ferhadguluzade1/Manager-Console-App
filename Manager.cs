using Manager_Console_App;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagerApp
{
    public class Manager<T> where T : BaseEntity
    {
        private readonly List<T> entities = new();

        public void Add(T entity)
        {
            if (entities.Any(e => e.Id == entity.Id))
            {
                Console.WriteLine($"ID {entity.Id} artıq movcuddur!");
                return;
            }
            entities.Add(entity);
            Console.WriteLine("Obyekt elave olundu.");
        }

        public void Remove(int id)
        {
            var entity = entities.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                Console.WriteLine($"ID {id} tapılmadı.");
                return;
            }
            entities.Remove(entity);
            Console.WriteLine("Obyekt silindi.");
        }

        public void Update(T entity)
        {
            var index = entities.FindIndex(e => e.Id == entity.Id);
            if (index == -1)
            {
                Console.WriteLine($"ID {entity.Id} tapılmadı.");
                return;
            }
            entities[index] = entity;
            Console.WriteLine("Obyekt yenilendi.");
        }

        public T GetById(int id)
        {
            var entity = entities.FirstOrDefault(e => e.Id == id);
            if (entity == null)
            {
                Console.WriteLine($"ID {id} tapılmadı.");
                return null;
            }
            return entity;
        }

        public List<T> GetAll() => entities;
    }
}
