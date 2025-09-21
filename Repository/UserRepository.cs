using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class UserRepository : Repository<UserModel>, IUserRepository
{
    public UserRepository(ApplicationDbContext context, BaseValidator<UserModel> validator)
        : base(context, validator) { }

    public async Task<IEnumerable<UserModel>> GetAllWithEmployeeAsync()
    {
        return await _context.Set<UserModel>()
            .Include(u => u.Employee)
            .ToListAsync();
    }
}
