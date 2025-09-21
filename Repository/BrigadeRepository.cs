using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class BrigadeRepository : Repository<BrigadeModel>
{
    public BrigadeRepository(ApplicationDbContext context, BaseValidator<BrigadeModel> validator)
         : base(context, validator) { }
}