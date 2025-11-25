using CA.ApplicationLayer.Features.TodoItems.Commands;
using CA.ApplicationLayer.Interfaces;
using CA.DomainLayer;
using CA.DomainLayer.Models;
using MediatR;

public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, OperationResult<int>> 
{
    private readonly IGenericRepository<TodoItem> _todoRepository;

    // ... (Constructor)

    public async Task<OperationResult<int>> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return OperationResult<int>.Failure("Title cannot be empty."); 
        }

        var todoItem = new TodoItem { Title = request.Title };
        await _todoRepository.AddAsync(todoItem);

        return OperationResult<int>.Success(todoItem.Id); 
    }
}