using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LoginRegisterForm1
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        // Your SQL connection string
        private string connectionString =
            "Server=DESKTOP-R24S7HH\\SQLEXPRESS;Initial Catalog=DBConnection;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void ShowPassCB_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTB.PasswordChar = ShowPassCB.Checked ? '\0' : '*';
            ConfirmPassTB.PasswordChar = ShowPassCB.Checked ? '\0' : '*';
        }

        private void SignUpB_Click(object sender, EventArgs e)
        {
            string username = UsernameTB.Text.Trim();
            string password = PasswordTB.Text.Trim();
            string confirm = ConfirmPassTB.Text.Trim();

            // -------------------------
            // 1. VALIDATION
            // -------------------------
            if (username == "" || password == "" || confirm == "")
            {
                MessageBox.Show("All fields are required.", "Error");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Error");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // -------------------------
                // 2. CHECK IF USER EXISTS
                // -------------------------
                string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @user";
                SqlCommand checkUserCmd = new SqlCommand(checkUserQuery, con);
                checkUserCmd.Parameters.AddWithValue("@user", username);

                int userExists = (int)checkUserCmd.ExecuteScalar();
                if (userExists > 0)
                {
                    MessageBox.Show("Username already exists. Try another one.", "Error");
                    return;
                }

                // -------------------------
                // 3. INSERT NEW USER
                // -------------------------
                string insertQuery = "INSERT INTO Users (Username, UserPassword) VALUES (@user, @pass)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                insertCmd.Parameters.AddWithValue("@user", username);
                insertCmd.Parameters.AddWithValue("@pass", password);

                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Account Created Successfully!", "Success");

                // -------------------------
                // 4. REDIRECT TO LOGIN
                // -------------------------
                this.Hide();
                SignIn login = new SignIn();
                login.Show();
            }
        }

        private void SignInLinkLabel_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignIn loginForm = new SignIn();
            loginForm.Show();
        }
    }
}