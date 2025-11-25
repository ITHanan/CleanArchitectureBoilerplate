using CA.DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.InfrastructureLayer.Data
{
    public class MockDatabase
    {
        public List<TodoItem> TodoItems { get; set; }

        public MockDatabase()
        {
            TodoItems = new List<TodoItem>()
            {
                new TodoItem { Id = 1, Title = "Buy groceries", IsDone = false },
                new TodoItem { Id = 2, Title = "Finish Clean Architecture project", IsDone = true },
                new TodoItem { Id = 3, Title = "Write unit tests", IsDone = false }
            };
        }
    }
}
