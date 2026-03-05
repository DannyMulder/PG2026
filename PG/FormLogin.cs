namespace PG
{
    public partial class FormLogin : Form
    {
        int guessCount = 0;
        public FormLogin()
        {
            InitializeComponent();
        }

        private void BtnLogIn_Click(object sender, EventArgs e)
        {
            string username = TxtUsername.Text;
            string password = TxtPassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }
            else if (guessCount >= 2)
            {
                MessageBox.Show("Too many failed login attempts. Please try again later.");
                return;
            }
            
            if (username == "1" && password == "!")
            {
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                WrongPassword.Text = "Inloggegevens\n Onjuist";
            }
            guessCount++;
        }




















        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
