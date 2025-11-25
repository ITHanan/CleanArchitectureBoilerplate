using CA.ApplicationLayer.Features.TodoItems.Commands;
using CA.ApplicationLayer.Features.TodoItems.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TodoItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Data }, command);
            }
            else
            {
                return BadRequest(new { result.ErrorMessage });
            }
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            // I need to implement the logic to retrieve a TodoItem by its ID.
            // For now, return NotFound() as a placeholder.

            /*
            var query = new GetTodoItemByIdQuery(id);
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
            {
                return NotFound(result.ErrorMessage);
            }

            return Ok(result.Value);
            */
            return NotFound();
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllTodosQuery();
            var result = await _mediator.Send(query);

            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = result.ErrorMessage });
            }
        }
    }
}
