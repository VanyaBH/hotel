using System;
using System.ComponentModel;
using System.Windows.Forms;
using hotel.Data;
using hotel.Repositories;
using hotel.Services;
using hotel.UI;

namespace hotel.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public LoginForm()
            : this(CreateAuthServiceOrNull())
        {
        }

        public LoginForm(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            AppTheme.ApplyLogin(this, pnlBrand, pnlCard, btnLogin, btnExit);
        }

        private static IAuthService CreateAuthServiceOrNull()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return null;
            }

            PostgresConnectionFactory connectionFactory = new PostgresConnectionFactory();
            UserRepository userRepository = new UserRepository(connectionFactory);
            return new AuthService(userRepository);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_authService == null)
            {
                MessageBox.Show(
                    "Форма открыта в режиме конструктора. Подключение к базе не выполняется.",
                    "Конструктор",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                lblError.Visible = false;
                var result = _authService.Login(txtLogin.Text, txtPassword.Text);

                if (!result.IsSuccess)
                {
                    lblError.Text = result.Message;
                    lblError.Visible = true;
                    return;
                }

                Hide();
                using (MainForm mainForm = new MainForm(result.User))
                {
                    mainForm.ShowDialog(this);
                }

                txtPassword.Clear();
                Show();
                Activate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось выполнить вход.\r\n\r\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}