using CA.ApplicationLayer.Interfaces;
using CA.DomainLayer;
using CA.InfrastructureLayer.Data;
using CA.DomainLayer.Models; // Needed to cast TodoItem
using System.Reflection; // Needed to access the Id property

namespace CA.InfrastructureLayer.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly List<T> _dataSet;

        public GenericRepository(MockDatabase context) // Inject MockDatabase instead of AppDbContext
        {
            // Logic to link the generic T to the specific List in the MockDatabase
            if (typeof(T) == typeof(TodoItem))
            {
                // Unbox the List<TodoItem> as List<T>
                _dataSet = (List<T>)(object)context.TodoItems;
            }
            else
            {
                // Handle other entity types if you add them to MockDatabase
                _dataSet = new List<T>();
            }
        }

        // --- Helper to get Id property (since we don't have a common base entity) ---
        private static int? GetEntityId(T entity) =>
            (int?)entity.GetType().GetProperty("Id")?.GetValue(entity);

        // --- Helper to find an entity by ID ---
        private T? FindById(int id) =>
            _dataSet.FirstOrDefault(e => GetEntityId(e) == id);

        // --- Helper for exception message (kept as is) ---
        private static string GetExceptionMessage(Exception ex) =>
            ex.InnerException?.Message ?? ex.Message;

        // ------------------------------------------------------------------
        // --- CRUD Operations (In-Memory) ---
        // ------------------------------------------------------------------

        public Task<OperationResult<T>> AddAsync(T entity, CancellationToken cancellationToken)
        {
            try
            {
                _dataSet.Add(entity); // Add directly to the List
                return Task.FromResult(OperationResult<T>.Success(entity));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<T>.Failure(GetExceptionMessage(ex)));
            }
        }

        public Task<OperationResult<bool>> DeleteByIdAsync(int id)
        {
            try
            {
                var entity = FindById(id);

                if (entity == null)
                {
                    return Task.FromResult(OperationResult<bool>.Failure("Entity not found"));
                }

                _dataSet.Remove(entity); // Remove from the List
                return Task.FromResult(OperationResult<bool>.Success(true));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<bool>.Failure(GetExceptionMessage(ex)));
            }
        }

        public Task<OperationResult<bool>> DeleteAllAsync()
        {
            try
            {
                _dataSet.Clear(); // Clear the list
                return Task.FromResult(OperationResult<bool>.Success(true));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<bool>.Failure(GetExceptionMessage(ex)));
            }
        }

        public Task<OperationResult<IEnumerable<T>>> GetAllAsync()
        {
            try
            {
                // Return a copy of the list
                return Task.FromResult(OperationResult<IEnumerable<T>>.Success(_dataSet.ToList()));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<IEnumerable<T>>.Failure(GetExceptionMessage(ex)));
            }
        }

        public Task<OperationResult<T>> GetByIdAsync(int id)
        {
            try
            {
                var entity = FindById(id);

                return Task.FromResult(entity != null
                    ? OperationResult<T>.Success(entity)
                    : OperationResult<T>.Failure("Entity not found"));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<T>.Failure(GetExceptionMessage(ex)));
            }
        }

        public Task<OperationResult<T>> UpdateAsync(T entity, CancellationToken cancellationToken)
        {
            try
            {
                var id = GetEntityId(entity);
                var existingEntity = FindById(id.GetValueOrDefault());

                if (existingEntity == null)
                {
                    return Task.FromResult(OperationResult<T>.Failure("Entity not found for update"));
                }

                // In-memory update relies on the reference, but for completeness, we can replace it:
                int index = _dataSet.IndexOf(existingEntity);
                if (index != -1)
                {
                    _dataSet[index] = entity;
                }

                return Task.FromResult(OperationResult<T>.Success(entity));
            }
            catch (Exception ex)
            {
                return Task.FromResult(OperationResult<T>.Failure(GetExceptionMessage(ex)));
            }
        }

        public IQueryable<T> AsQueryable()
        {
            return _dataSet.AsQueryable();
        }
    }
}