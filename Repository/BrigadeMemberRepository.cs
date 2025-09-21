using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class BrigadeMemberRepository : Repository<BrigadeMemberModel>, IBrigadeMemberRepository
{
    public BrigadeMemberRepository(ApplicationDbContext context, BaseValidator<BrigadeMemberModel> validator)
         : base(context, validator) { }

    public async Task<IEnumerable<BrigadeMemberModel>> GetAllWithEmployeeAsync()
    {
        return await _context.Set<BrigadeMemberModel>()
            .Include(x => x.Employee)
            .ToListAsync();
    }
}