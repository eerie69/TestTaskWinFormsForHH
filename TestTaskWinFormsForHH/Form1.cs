using Microsoft.Data.SqlClient;
using System.Data;
using TestTaskWinFormsForHH.Data;

namespace TestTaskWinFormsForHH
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadLookups();
                LoadPersons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLookups()
        {
            var st = AppDB.ExecTable("dbo.sp_Status_List");
            InsertAllRow(st); 
            cbStatus.DataSource = st;
            cbStatus.DisplayMember = "name";
            cbStatus.ValueMember = "id";
            SafeSetComboIndex(cbStatus);


            var deps = AppDB.ExecTable("dbo.sp_Deps_List");
            InsertAllRow(deps);
            cbDep.DataSource = deps;
            cbDep.DisplayMember = "name";
            cbDep.ValueMember = "id";
            SafeSetComboIndex(cbDep);

            var posts = AppDB.ExecTable("dbo.sp_Posts_List");
            InsertAllRow(posts);
            cbPost.DataSource = posts;
            cbPost.DisplayMember = "name";
            cbPost.ValueMember = "id";
            SafeSetComboIndex(cbPost);

            var st2 = AppDB.ExecTable("dbo.sp_Status_List");
            cbStatusStat.DataSource = st2; 
            cbStatusStat.DisplayMember = "name";
            cbStatusStat.ValueMember = "id";
            SafeSetComboIndex(cbStatusStat);
        }

        private static void InsertAllRow(DataTable dt)
        {
            var row = dt.NewRow();
            row["id"] = DBNull.Value; 
            row["name"] = "Все";
            dt.Rows.InsertAt(row, 0);
        }

        private void SafeSetComboIndex(ComboBox cb)
        {
            if (cb.Items.Count > 0)
                cb.SelectedIndex = 0;
        }

        private void LoadPersons(string orderBy = "fio", string orderDir = "ASC")
        {
            var p = new[]
            {
            new SqlParameter("@StatusId",     cbStatus.SelectedValue  ?? (object)DBNull.Value),
            new SqlParameter("@DepId",        cbDep.SelectedValue     ?? (object)DBNull.Value),
            new SqlParameter("@PostId",       cbPost.SelectedValue    ?? (object)DBNull.Value),
            new SqlParameter("@LastNameLike", string.IsNullOrWhiteSpace(txtLastName.Text) ? (object)DBNull.Value : txtLastName.Text),
            new SqlParameter("@OrderBy",      orderBy),
            new SqlParameter("@OrderDir",     orderDir)
            };

            var dt = AppDB.ExecTable("dbo.sp_Persons_List", p);
            dgvPersons.AutoGenerateColumns = true;
            dgvPersons.DataSource = dt;

            if (dgvPersons.Columns["fio"] != null) dgvPersons.Columns["fio"].HeaderText = "ФИО";
            if (dgvPersons.Columns["status_name"] != null) dgvPersons.Columns["status_name"].HeaderText = "Статус";
            if (dgvPersons.Columns["dep_name"] != null) dgvPersons.Columns["dep_name"].HeaderText = "Отдел";
            if (dgvPersons.Columns["post_name"] != null) dgvPersons.Columns["post_name"].HeaderText = "Должность";
            if (dgvPersons.Columns["date_employ"] != null) dgvPersons.Columns["date_employ"].HeaderText = "Дата приёма";
            if (dgvPersons.Columns["date_uneploy"] != null) dgvPersons.Columns["date_uneploy"].HeaderText = "Дата увольнения";
        }
        private void btnApply_Click(object sender, EventArgs e) => LoadPersons();
        private void SetComboIndex(ComboBox cb)
        {
            if (cb.Items.Count > 0)
                cb.SelectedIndex = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            SetComboIndex(cbStatus);
            SetComboIndex(cbDep);
            SetComboIndex(cbPost);
            txtLastName.Clear();
            LoadPersons();
        }

        private void dgvPersons_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var col = dgvPersons.Columns[e.ColumnIndex].Name;
            string orderBy = col switch
            {
                "fio" => "fio",
                "status_name" => "status",
                "dep_name" => "dep",
                "post_name" => "post",
                "date_employ" => "date_employ",
                "date_uneploy" => "date_uneploy",
                _ => "fio"
            };

            string current = (dgvPersons.Tag as string) ?? "fio ASC";
            string dir = (current.StartsWith(orderBy) && current.EndsWith("ASC")) ? "DESC" : "ASC";
            dgvPersons.Tag = $"{orderBy} {dir}";

            LoadPersons(orderBy, dir);
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            if (cbStatusStat.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус");
                return;
            }

            var mode = rbEmploy.Checked ? "employ" : "uneploy";
            var p = new[]
            {
            new SqlParameter("@StatusId", (int)cbStatusStat.SelectedValue),
            new SqlParameter("@DateFrom", dtFrom.Value.Date),
            new SqlParameter("@DateTo",   dtTo.Value.Date),
            new SqlParameter("@Mode",     mode)
        };

            try
            {
                var dt = AppDB.ExecTable("dbo.sp_Persons_StatsByDay", p);
                dgvStats.AutoGenerateColumns = true;
                dgvStats.DataSource = dt;
                if (dgvStats.Columns["day"] != null) dgvStats.Columns["day"].HeaderText = "День";
                if (dgvStats.Columns["cnt"] != null) dgvStats.Columns["cnt"].HeaderText = "Количество";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
