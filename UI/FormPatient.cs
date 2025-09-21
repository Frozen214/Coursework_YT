using MedicalEmergencyCare.UI.FormDialog;
using System.IO;

namespace MedicalEmergencyCare.UI;

public partial class FormPatient : Form
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IRepository<PatientModel> PatientRepository;
    private List<PatientModel> Patients { get; set; } = new();

    public FormPatient(IRepository<PatientModel> patientRepository, IServiceProvider serviceProvider)
    {
        PatientRepository = patientRepository;
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private async void FormPatient_Load(object sender, EventArgs e)
    {
        await PatientsLoadAsync();
        GeneratePatientCards();
    }

    private async Task PatientsLoadAsync()
    {
        Patients = (await PatientRepository.GetAllAsync()).ToList();
    }

    private void GeneratePatientCards(List<PatientModel> list = null)
    {
        flowLayoutPanelPatients.Controls.Clear();

        var source = list ?? Patients;

        foreach (var patient in source)
        {
            var card = CreatePatientCard(patient);
            flowLayoutPanelPatients.Controls.Add(card);
        }
    }

    private Control CreatePatientCard(PatientModel patient)
    {
        var card = new Guna.UI2.WinForms.Guna2Panel
        {
            Width = 305,
            Height = 185,
            BorderRadius = 10,
            BorderThickness = 1,
            BorderColor = Color.Gray,
            Margin = new Padding(10),
            Padding = new Padding(10)
        };

        Color captionColor = Color.Gray;

        var nameCaption = new Label
        {
            Text = "ФИО:",
            AutoSize = true,
            Location = new Point(10, 10),
            Font = new Font("Segoe UI", 9F),
            ForeColor = captionColor
        };

        var nameLabel = new Label
        {
            Text = $"{patient.LastName} {patient.FirstName} {patient.MiddleName}",
            AutoSize = true,
            Location = new Point(10, 25),
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Black
        };

        var birthCaption = new Label
        {
            Text = "Дата рождения:",
            AutoSize = true,
            Location = new Point(10, 50),
            Font = new Font("Segoe UI", 9F),
            ForeColor = captionColor
        };

        var birthLabel = new Label
        {
            Text = patient.BirthDate.ToShortDateString(),
            AutoSize = true,
            Location = new Point(10, 65),
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Black
        };

        var phoneCaption = new Label
        {
            Text = "Телефон:",
            AutoSize = true,
            Location = new Point(10, 90),
            Font = new Font("Segoe UI", 9F),
            ForeColor = captionColor
        };

        var phoneLabel = new Label
        {
            Text = patient.PhoneNumber,
            AutoSize = true,
            Location = new Point(10, 105),
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Black
        };

        var editButton = new Guna.UI2.WinForms.Guna2Button
        {
            Text = "Изменить",
            FillColor = Color.SteelBlue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F),
            Size = new Size(120, 35),
            BorderRadius = 10,
            Location = new Point(10, 135),
            Animated = true,
            TextAlign = HorizontalAlignment.Center,
            Image = ConvertBytesToImage(Properties.Resources.edit),
            ImageAlign = HorizontalAlignment.Center,
            ImageSize = new Size(18, 18),
            Cursor = Cursors.Hand,
        };
        editButton.Click += (s, e) => EditPatient(patient);

        var deleteButton = new Guna.UI2.WinForms.Guna2Button
        {
            Text = "Удалить",
            FillColor = Color.FromArgb(255, 128, 128),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F),
            Size = new Size(120, 35),
            BorderRadius = 10,
            Location = new Point(135, 135),
            Animated = true,
            TextAlign = HorizontalAlignment.Center,
            Image = ConvertBytesToImage(Properties.Resources.deleted),
            ImageAlign = HorizontalAlignment.Center,
            ImageSize = new Size(18, 18),
            Cursor = Cursors.Hand,
        };
        deleteButton.Click += async (s, e) => await DeletePatientAsync(patient);

        var historyButton = new Guna.UI2.WinForms.Guna2Button
        {
            FillColor = Color.Orange,
            Size = new Size(35, 35),
            BorderRadius = 10,
            Location = new Point(260, 135),
            Animated = true,
            Image = ConvertBytesToImage(Properties.Resources.history),
            ImageAlign = HorizontalAlignment.Center,
            ImageSize = new Size(18, 18),
            Cursor = Cursors.Hand
        };
        historyButton.Click += (s, e) =>
        {
            var patientRepository = _serviceProvider.GetRequiredService<ICallDetailRepository>();
            var historyForm = new FormHistoryCalls(patient, patientRepository);
            historyForm.ShowDialog();
        };

        card.Controls.Add(nameCaption);
        card.Controls.Add(nameLabel);
        card.Controls.Add(birthCaption);
        card.Controls.Add(birthLabel);
        card.Controls.Add(phoneCaption);
        card.Controls.Add(phoneLabel);
        card.Controls.Add(editButton);
        card.Controls.Add(deleteButton);
        card.Controls.Add(historyButton);

        return card;
    }

    private async Task DeletePatientAsync(PatientModel patient)
    {
        var result = MessageBox.Show("Вы уверены, что хотите удалить пациента?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result == DialogResult.Yes)
        {
            await PatientRepository.DeleteAsync(patient.PatientId);
            Patients.Remove(patient);
            GeneratePatientCards();
        }
    }

    private void EditPatient(PatientModel patient)
    {
        var form = ActivatorUtilities.CreateInstance<FormEditPatient>(
                    Program.ServiceProvider, patient);
        if (form.ShowDialog() == DialogResult.OK)
        {
            GeneratePatientCards();
        }
    }

    private Image ConvertBytesToImage(byte[] imageBytes)
    {
        using var ms = new MemoryStream(imageBytes);
        return Image.FromStream(ms);
    }

    private void guna2TextBox1_TextChanged(object sender, EventArgs e)
    {
        string searchText = guna2TextBox1.Text.Trim().ToLower();

        var filteredPatients = Patients
            .Where(p =>
                $"{p.LastName} {p.FirstName} {p.MiddleName}".ToLower().Contains(searchText) ||
                p.PhoneNumber.ToLower().Contains(searchText) ||
                p.InsuranceNumber.ToLower().Contains(searchText))
            .ToList();

        GeneratePatientCards(filteredPatients);
    }

    private async void guna2Button1_Click(object sender, EventArgs e)
    {
        var form = _serviceProvider.GetRequiredService<FormEditPatient>();

        if (form.ShowDialog() == DialogResult.OK)
        {
            await PatientsLoadAsync();
            GeneratePatientCards();
        }
    }
}
