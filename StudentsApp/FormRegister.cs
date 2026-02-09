using System;
using System.Windows.Forms;

namespace StudentsApp
{
    public class FormRegister : Form
    {
        private readonly TextBox _txtName;
        private readonly TextBox _txtEmail;
        private readonly TextBox _txtAge;
        private readonly Button _btnSubmit;
        private readonly Button _btnCancel;

        public FormRegister()
        {
            Text = "Új diák rögzítése";
            Width = 420;
            Height = 240;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblName = new Label { Text = "Név:", Left = 12, Top = 20, Width = 100 };
            var lblEmail = new Label { Text = "Email:", Left = 12, Top = 60, Width = 100 };
            var lblAge = new Label { Text = "Életkor:", Left = 12, Top = 100, Width = 100 };

            _txtName = new TextBox { Left = 120, Top = 16, Width = 260 };
            _txtEmail = new TextBox { Left = 120, Top = 56, Width = 260 };
            _txtAge = new TextBox { Left = 120, Top = 96, Width = 80 };

            _btnSubmit = new Button { Text = "Submit", Left = 120, Top = 140, Width = 120, Height = 32 };
            _btnCancel = new Button { Text = "Mégse", Left = 260, Top = 140, Width = 120, Height = 32 };

            Controls.Add(lblName);
            Controls.Add(lblEmail);
            Controls.Add(lblAge);
            Controls.Add(_txtName);
            Controls.Add(_txtEmail);
            Controls.Add(_txtAge);
            Controls.Add(_btnSubmit);
            Controls.Add(_btnCancel);

            AcceptButton = _btnSubmit;
            CancelButton = _btnCancel;

            _btnSubmit.Click += BtnSubmit_Click;
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            var name = _txtName.Text.Trim();
            var email = _txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("A név és email megadása kötelező.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(_txtAge.Text.Trim(), out int age) || age <= 0 || age > 130)
            {
                MessageBox.Show("Érvénytelen életkor.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var db = new Database();
                db.EnsureTable();
                db.InsertStudent(new Student { Name = name, Email = email, Age = age });

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mentési hiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
