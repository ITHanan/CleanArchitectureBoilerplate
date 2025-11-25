using AutoMapper;
using CA.ApplicationLayer.DTOs;
using CA.DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA.ApplicationLayer.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map from the Domain entity to the DTO
            CreateMap<TodoItem, TodoItemDto>();

            // Optionally, map from a DTO/Command back to the entity (if needed for creation/updates)
            //CreateMap<CreateTodoItemCommand, TodoItem>(); 
        }
    }
}
