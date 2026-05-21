using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Facade2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AuthenticateFacade("admin", "admin123");
        }
        private void AuthenticateFacade(string login, string password)
        {
            UserValidator validator = new UserValidator();
            PasswordHasher hasher = new PasswordHasher();
            UserRepository repository = new UserRepository();
            if (!validator.IsValid(login, password))
            {
                MessageBox.Show("Ошибка: поля не могут быть пустыми!", "Статус подсистемы",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string hash = hasher.Hash(password);
            if (!repository.VerifyUser(login, hash))
            {
                MessageBox.Show("Ошибка: неверный логин или пароль.", "Статус подсистемы",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Авторизация успешно пройдена!", "Статус подсистемы",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}