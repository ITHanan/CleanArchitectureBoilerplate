using CA.ApplicationLayer.DTOs;
using CA.DomainLayer;
using CA.DomainLayer.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.ApplicationLayer.Features.TodoItems.Queries
{
    public class GetAllTodosQuery : IRequest<OperationResult<List<TodoItemDto>>> 
    {
    }
}
