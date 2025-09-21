namespace MedicalEmergencyCare.UI.FormDialog;

public partial class FormHistoryCalls : Form
{
    private readonly ICallDetailRepository _callRepository;
    private readonly PatientModel _patient;
    public FormHistoryCalls(PatientModel patient, ICallDetailRepository callRepository)
    {
        _patient = patient;
        _callRepository = callRepository;
        InitializeComponent();
    }

    private async void FormHistoryCalls_Load(object sender, EventArgs e)
    {
        await LoadHistory();
        if (dataGridViewHistoryCalls.RowCount > 0)
        {
            SetConfigurationGrid();
        }
    }

    private async Task LoadHistory()
    {
        var callHistory = await _callRepository.GetPatientHistoryProjectionAsync(_patient.PatientId);
        dataGridViewHistoryCalls.DataSource = callHistory;
    }

    private void SetConfigurationGrid()
    {
        dataGridViewHistoryCalls.Columns["Notes"].Visible = false;
        dataGridViewHistoryCalls.Columns["Treatment"].Visible = false;
        dataGridViewHistoryCalls.Columns["CallDetailId"].Visible = false;
    }
}
