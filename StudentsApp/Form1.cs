using System;
using System.Linq;
using System.Windows.Forms;

namespace StudentsApp
{
    public class Form1 : Form
    {
        private readonly DataGridView _grid;
        private readonly Button _btnImportCsv;
        private readonly Button _btnRefresh;
        private readonly Button _btnRegister;
        private Button button1;
        private readonly Label _status;

        public Form1()
        {
            Text = "StudentsApp – CSV → MySQL (NuGet nélkül)";
            Width = 900;
            Height = 550;
            StartPosition = FormStartPosition.CenterScreen;

            _btnImportCsv = new Button { Text = "CSV import", Width = 120, Height = 32, Left = 12, Top = 12 };
            _btnRefresh = new Button { Text = "Frissítés", Width = 120, Height = 32, Left = 144, Top = 12 };
            _btnRegister = new Button { Text = "Új diák", Width = 120, Height = 32, Left = 276, Top = 12 };
            _status = new Label { Text = "", AutoSize = false, Left = 420, Top = 18, Width = 440, Height = 24 };

            _grid = new DataGridView
            {
                Left = 12,
                Top = 56,
                Width = 860,
                Height = 440,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.Add(_btnImportCsv);
            Controls.Add(_btnRefresh);
            Controls.Add(_btnRegister);
            Controls.Add(_status);
            Controls.Add(_grid);

            Load += Form1_Load;
            _btnRefresh.Click += (s, e) => LoadGrid();
            _btnImportCsv.Click += BtnImportCsv_Click;
            _btnRegister.Click += BtnRegister_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var db = new Database();
                db.EnsureTable();
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Indítási hiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid()
        {
            try
            {
                var db = new Database();
                var students = db.GetStudents();
                _grid.DataSource = students;
                _status.Text = $"Rekordok: {students.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lekérdezési hiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var frm = new FormRegister();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                LoadGrid();
            }
        }

        private void BtnImportCsv_Click(object sender, EventArgs e)
        {
             var ofd = new OpenFileDialog
            {
                Filter = "CSV fájl (*.csv)|*.csv|Minden fájl (*.*)|*.*",
                Title = "CSV kiválasztása"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var students = CsvLoader.LoadStudents(ofd.FileName);

                // CSV Id mezőt nem mentjük (DB AUTO_INCREMENT), csak a többit
                var cleaned = students
                    .Where(s => !string.IsNullOrWhiteSpace(s.Name)
                             && !string.IsNullOrWhiteSpace(s.Email)
                             && s.Age > 0)
                    .Select(s => new Student { Name = s.Name, Email = s.Email, Age = s.Age })
                    .ToList();

                var db = new Database();
                db.EnsureTable();
                int saved = db.InsertStudents(cleaned);

                LoadGrid();
                MessageBox.Show($"Import kész! Mentett rekordok: {saved}", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CSV import hiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(334, 231);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(759, 477);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.ResumeLayout(false);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
