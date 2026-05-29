namespace WinForms_Microsoft_10
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guestButton_Click(object sender, EventArgs e)
        {
            CurrentUser.user = new Models.User { Id = -1, Name = "", Role = 0 };
            GoToNextForm();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            using (var db = new Models.ShoesContext())
            {
                try
                {
                    CurrentUser.user = db.Users.Where(u => u.Login == loginTextBox.Text && u.Password == passwordTextBox.Text).First();
                    GoToNextForm();
                }
                catch (Exception ex)
                {
                    Helper.PrintError("Ошибка при входе! Попробуйте другой логи или пароль", "Ошибка");
                }
            }
        }

        private void GoToNextForm()
        {
            MainForm form = new MainForm(this);
            this.Hide();
            form.Show();
        }
    }
}
