using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            this.Text = "QUẢN LÝ SIÊU THỊ MINI";
            this.Width = 500;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterScreen;

            Button btnCustomer = new Button();
            btnCustomer.Text = "Quản lý khách hàng";
            btnCustomer.Width = 200;
            btnCustomer.Height = 50;
            btnCustomer.Left = 140;
            btnCustomer.Top = 50;

            btnCustomer.Click += (s, e) =>
            {
                FormCustomerManagement form = new FormCustomerManagement();
                form.ShowDialog();
            };

            Button btnCategory = new Button();
            btnCategory.Text = "Quản lý danh mục";
            btnCategory.Width = 200;
            btnCategory.Height = 50;
            btnCategory.Left = 140;
            btnCategory.Top = 120;

            btnCategory.Click += (s, e) =>
            {
                FormCategoryManagement form = new FormCategoryManagement();
                form.ShowDialog();
            };

            this.Controls.Add(btnCustomer);
            this.Controls.Add(btnCategory);
        }
    }
}