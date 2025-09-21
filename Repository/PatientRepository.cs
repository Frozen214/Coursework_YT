using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class PatientRepository : Repository<PatientModel>
{
    public PatientRepository(ApplicationDbContext context, BaseValidator<PatientModel> validator)
         : base(context, validator)
    { }
}
