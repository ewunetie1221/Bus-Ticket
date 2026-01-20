using System;
using System.Windows.Forms;

namespace Bus_Ticket
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        // We are not using a designer file for RegisterForm, so we define the InitializeComponent here.
        // But note: The error about duplicate InitializeComponent might be because we have two partial class definitions.
        // We are making RegisterForm a partial class and moving the designer-generated code to a separate file.
        // Alternatively, we can keep the InitializeComponent in this file and not have a separate designer file.
        // Since we are having errors, let me restructure: We'll create a separate designer file for RegisterForm.

        // Event handlers
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtNewUsername.Text.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // In a real app, you would save to database here
            MessageBox.Show("Registration successful! You can now login with your new account.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}