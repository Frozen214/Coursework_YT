using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class CallRepository : Repository<CallModel>
{
    public CallRepository(ApplicationDbContext context, BaseValidator<CallModel> validator)
         : base(context, validator) { }
}

