using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;
    private readonly BaseValidator<T> _validator;

    public Repository(ApplicationDbContext context, BaseValidator<T> validator)
    {
        _context = context;
        _dbSet = _context.Set<T>();
        _validator = validator;
    }

    public async Task<OperationResult> CreateAsync(T entity)
    {
        var validationErrors = _validator.ValidateEntity(entity);
        if (validationErrors.Any())
        {
            return new OperationResult
            {
                Success = false,
                ValidationErrors = validationErrors
            };
        }

        try
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true };
        }
        catch
        {
            return new OperationResult
            {
                Success = false,
                ValidationErrors = new List<string> { "Ошибка при добавлении данных." }
            };
        }
    }

    public async Task<OperationResult> UpdateAsync(T entity)
    {
        var validationErrors = _validator.ValidateEntity(entity);
        if (validationErrors.Any())
        {
            return new OperationResult
            {
                Success = false,
                ValidationErrors = validationErrors
            };
        }

        try
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true };
        }
        catch
        {
            return new OperationResult
            {
                Success = false,
                ValidationErrors = new List<string> { "Ошибка при обновлении данных." }
            };
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
                return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }
}
