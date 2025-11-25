using CA.ApplicationLayer.Features.TodoItems.Queries;
using CA.ApplicationLayer.Interfaces;
using CA.DomainLayer;
using CA.DomainLayer.Models;
using CA.ApplicationLayer.DTOs; 
using AutoMapper;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;

namespace CA.ApplicationLayer.UnitTests;

[TestFixture]
public class GetAllTodosQueryHandlerTests
{
    private Mock<IGenericRepository<TodoItem>> _mockRepo;
    private Mock<IMapper> _mockMapper;
    private GetAllTodosQueryHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockRepo = new Mock<IGenericRepository<TodoItem>>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetAllTodosQueryHandler(_mockRepo.Object, _mockMapper.Object);
    }

    [Test]
    public async Task Handle_ShouldReturnListOfTodoItems_WhenRepositorySucceeds()
    {
        // Arrange 
        var todoItems = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Task 1" },
            new TodoItem { Id = 2, Title = "Task 2" }
        };

        var todoDtos = todoItems.Select(t => new TodoItemDto { Id = t.Id, Title = t.Title }).ToList();

        _mockRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(OperationResult<IEnumerable<TodoItem>>.Success(todoItems));

       
        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(It.IsAny<IEnumerable<TodoItem>>()))
            .Returns(todoDtos);

        var query = new GetAllTodosQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsSuccess);
       
        Assert.AreEqual(2, result.Data.Count);
    }
}