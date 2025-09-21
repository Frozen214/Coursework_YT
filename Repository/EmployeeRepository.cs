using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class EmployeeRepository : Repository<EmployeeModel>
{
    public EmployeeRepository(ApplicationDbContext context, BaseValidator<EmployeeModel> validator)
         : base(context, validator)
    { }
}