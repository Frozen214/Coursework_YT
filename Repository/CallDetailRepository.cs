using MedicalEmergencyCare.Domain.Validate;

namespace MedicalEmergencyCare.UI.Repository;

public class CallDetailRepository : Repository<CallDetailModel>, ICallDetailRepository
{
    public CallDetailRepository(ApplicationDbContext context, BaseValidator<CallDetailModel> validator)
         : base(context, validator) { }

    public async Task<IEnumerable<PatientCallHistoryDto>> GetPatientHistoryProjectionAsync(int patientId)
    {
        return await _context.CallDetails
            .Where(cd => cd.PatientId == patientId)
            .Select(cd => new PatientCallHistoryDto
            {
                CallDetailId = cd.CallDetailId,
                ReceivedAt = cd.Call.ReceivedAt,
                Address = cd.Call.Address,
                Complaint = cd.Call.Complaint,
                UrgencyLevel = cd.Call.UrgencyLevel,
                Status = cd.Call.Status,
                EmployeeName = cd.Call.Employee.LastName,
                BrigadeName = cd.Call.AssignedBrigade != null ? cd.Call.AssignedBrigade.Name : null,
                ArrivalTime = cd.ArrivalTime,
                DepartureTime = cd.DepartureTime,
                Diagnosis = cd.Diagnosis,
                Treatment = cd.Treatment,
                Hospitalized = cd.Hospitalized,
                Notes = cd.Notes
            })
            .OrderByDescending(dto => dto.ReceivedAt)
            .ToListAsync();
    }
}