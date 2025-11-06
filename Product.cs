using Manager_Console_App;

namespace ManagerApp
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Price: {Price}";
        }
    }
}

