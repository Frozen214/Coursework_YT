using MedicalEmergencyCare.UI.FormDialog;

namespace MedicalEmergencyCare.UI;

public partial class FormAdmin : Form
{
    private List<UserModel> _users = new();
    private readonly IUserRepository _userRepository;
    private readonly IRepository<EmployeeModel> _employeeRepository;

    public FormAdmin(IUserRepository userRepository, IRepository<EmployeeModel> employeeRepository)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        InitializeComponent();
        ConfigureDataGridView();
        dataGridViewAdmins.CellContentClick += dataGridViewAdmins_CellContentClick;
    }

    private async void FormAdmin_Load(object sender, EventArgs e)
    {
        await LoadUsersAsync();
    }

    private void ConfigureDataGridView()
    {
        dataGridViewAdmins.AutoGenerateColumns = false;
        dataGridViewAdmins.AllowUserToAddRows = false;
        dataGridViewAdmins.AllowUserToDeleteRows = false;
        dataGridViewAdmins.RowHeadersVisible = false;
        dataGridViewAdmins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewAdmins.MultiSelect = false;

        var columns = new[]
        {
            new DataGridViewTextBoxColumn { Name = "UserId", DataPropertyName = "UserId", HeaderText = "ID", Visible = false },
            new DataGridViewTextBoxColumn { Name = "Login", DataPropertyName = "Login", HeaderText = "Логин", Width = 150 },
            new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "Role", HeaderText = "Роль", Width = 100 },
            new DataGridViewTextBoxColumn
            {
                Name = "EmployeeName",
                HeaderText = "ФИО сотрудника",
                Width = 200
            },
            new DataGridViewTextBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Активность",
                Width = 100
            }
        };
        dataGridViewAdmins.Columns.AddRange(columns);

        var buttonStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(180, 180, 180),
            ForeColor = Color.White,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            SelectionBackColor = Color.FromArgb(70, 70, 70),
            SelectionForeColor = Color.White
        };

        void AddButton(string name, string text)
        {
            dataGridViewAdmins.Columns.Add(new DataGridViewButtonColumn
            {
                Name = name,
                Text = text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = buttonStyle,
                Width = 120
            });
        }

        AddButton("Edit", "Изменить");
        AddButton("Delete", "Удалить");
        AddButton("Assign", "Выдать аккаунт");
        AddButton("ToggleBlock", "Блокировка");
    }

    private async Task LoadUsersAsync()
    {
        var allUsers = await _userRepository.GetAllWithEmployeeAsync();
        _users = allUsers.ToList();

        dataGridViewAdmins.Rows.Clear();

        foreach (var user in _users)
        {
            var fio = user.Employee != null
                ? $"{user.Employee.LastName} {user.Employee.FirstName} {user.Employee.MiddleName}"
                : "Нет владельца";

            var index = dataGridViewAdmins.Rows.Add();
            var row = dataGridViewAdmins.Rows[index];

            row.Cells["UserId"].Value = user.UserId;
            row.Cells["Login"].Value = user.Login;
            row.Cells["Role"].Value = user.Role?.ToString();
            row.Cells["EmployeeName"].Value = fio;
            row.Cells["IsActive"].Value = user.IsActive ? "Активен" : "Заблокирован";
        }
    }

    private async void dataGridViewAdmins_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        var user = _users[e.RowIndex];
        var column = dataGridViewAdmins.Columns[e.ColumnIndex].Name;

        switch (column)
        {
            case "Edit":
                await EditUser(user);
                break;
            case "Delete":
                await DeleteUserAsync(user);
                break;
            case "Assign":
                await AssignAccountAsync(user);
                break;
            case "ToggleBlock":
                await ToggleBlockAsync(user);
                break;
        }
    }

    private async Task EditUser(UserModel user)
    {
        var form = new FormEditUser(_userRepository, user);
        if (form.ShowDialog() == DialogResult.OK)
            await LoadUsersAsync();
    }

    private async Task DeleteUserAsync(UserModel user)
    {
        var result = MessageBox.Show($"Вы действительно хотите удалить пользователя \"{user.Login}\"?",
            "Удаление пользователя", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            await _userRepository.DeleteAsync(user.UserId);
            await LoadUsersAsync();
        }
    }

    private async Task AssignAccountAsync(UserModel user)
    {
        if (user.Employee != null)
        {
            MessageBox.Show("Аккаунт уже закреплен за сотрудником.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var form = new FormAssignAccount(_employeeRepository, user);
        if (form.ShowDialog() == DialogResult.OK)
            await LoadUsersAsync();
    }

    private async Task ToggleBlockAsync(UserModel user)
    {
        var action = user.IsActive ? "заблокировать" : "разблокировать";
        var result = MessageBox.Show($"Вы действительно хотите {action} аккаунт \"{user.Login}\"?",
            "Изменение статуса", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            user.IsActive = !user.IsActive;
            await _userRepository.UpdateAsync(user);
            await LoadUsersAsync();
        }
    }

    private async void guna2ButtonAdd_Click(object sender, EventArgs e)
    {
        var form = new FormEditUser(_userRepository, new UserModel());
        if (form.ShowDialog() == DialogResult.OK)
            await LoadUsersAsync();
    }
}
