using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinForms_Microsoft_10.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WinForms_Microsoft_10
{
    public partial class MainForm : Form
    {
        private Form parrentForm;
        private string? currentSort = null;
        private int? currentOrderBy = null;
        private string? findQuery = null;

        public MainForm(Form parrentForm)
        {
            InitializeComponent();
            this.parrentForm = parrentForm;
            userName.Text = CurrentUser.user.Name;
            flowLayoutPanel1.BackColor = ColorTranslator.FromHtml("#7FFF00");
            var userRole = (Roles)CurrentUser.user.Role;
            if (userRole == Roles.Unotirized || userRole == Roles.Client)
            {
                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
                comboBox1.Visible = false;
                comboBox2.Visible = false;
                findTextBox.Visible = false;
                createProductButton.Visible = false;
            }

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }



        public async void LoadComboBoxes()
        {
            using (var db = new Models.ShoesContext())
            {
                foreach (var supplier in db.Supliers)
                {
                    comboBox2.Items.Add(supplier.SupplierName);
                }
            }
        }

        public async void LoadListData(int? orderBy = null, string? sort = null, string? findQuery = null)
        {
            using (var db = new Models.ShoesContext())
            {
                flowLayoutPanel1.Controls.Clear();

                var tovars = db.Tovars
                            .Include(t => t.Category)
                            .Include(t => t.Supplier)
                            .Include(t => t.Creator)
                            .AsQueryable();

                if (sort != null)
                    tovars = tovars.Where(t => t.Supplier.SupplierName == sort);

                if (findQuery != null)
                    tovars = tovars.Where(t => t.TovarName.Contains(findQuery) || t.Description.Contains(findQuery) || t.Article.Contains(findQuery));

                if (orderBy == 1)
                    tovars = tovars.OrderBy(t => t.TovarName);

                if (orderBy == 2)
                    tovars = tovars.OrderByDescending(t => t.TovarName);

                foreach (var tovar in tovars.ToList())
                    flowLayoutPanel1.Controls.Add(new TovarCard(tovar, this));
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            parrentForm.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0) { currentOrderBy = null; }
            else { currentOrderBy = comboBox1.SelectedIndex; }
            LoadListData(currentOrderBy, currentSort, findQuery);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0) { currentSort = null; }
            else { currentSort = comboBox2.SelectedItem.ToString(); }
            LoadListData(currentOrderBy, currentSort, findQuery);
        }

        private void findTextBox_TextChanged(object sender, EventArgs e)
        {
            if (findTextBox.Text == "") { findQuery = null; }
            else { findQuery = findTextBox.Text; }
            LoadListData(currentOrderBy, currentSort, findQuery);
        }

        private void createProductButton_Click(object sender, EventArgs e)
        {
            TovarForm form = new TovarForm(this);
            form.Show();
            this.Hide();
        }

        private void MainForm_VisibleChanged(object sender, EventArgs e)
        {
            try
            {
                LoadListData();
                LoadComboBoxes();
            }
            catch (Exception ex)
            {
                Helper.PrintError(ex.Message, "Ошибка");
            }
        }
    }
}
