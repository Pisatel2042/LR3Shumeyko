using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR3Shumeyko.Model;

namespace LR3Shumeyko.View
{
    public partial class FormAddUsers : Form
    {
        public FormAddUsers()
        {
            InitializeComponent();
        }
        Model1 Model1 = new Model1();
        private void FormAddUsers_Load(object sender, EventArgs e)
        {
           bindingSourceRole.DataSource = Model1.Roles.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,6}$", RegexOptions.IgnoreCase);
            if (reg.IsMatch(textBoxEmail.Text))
            {
                MessageBox.Show("Почта не соотвествует требованиям!");
                return;
            }

            if (textBoxPassword.Text.Equals(textBoxrRpeatPassword.Text))
            {
                MessageBox.Show("Пароли не равны");
                return;
            }
            if (String.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                String.IsNullOrWhiteSpace(textBoxPassword.Text) ||
                String.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                String.IsNullOrWhiteSpace(textBoxSecondName.Text) ||
                !maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля ");
                return;
            }

            Users users = new Users();
            users.ID = 0;
            users.Login = textBoxLogin.Text;
            users.Password = textBoxPassword.Text;
            users.Email = textBoxEmail.Text;
            users.Phone = maskedTextBox1.Text;
            users.First_Name = textBoxFirstName.Text;
            users.Second_Name = textBoxSecondName.Text;
            users.RoleID = (int)comboBoxRole.SelectedValue;
            users.Gender = radioButtonMen.Checked ? "Мужской" : "Жеский";

            try 
            {
                Model1.Users.Add(users);
                Model1.SaveChanges();
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
               
            }
            MessageBox.Show("Данные добавлены!");
            Close();
        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
