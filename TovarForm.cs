using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinForms_Microsoft_10.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinForms_Microsoft_10
{
    public partial class TovarForm : Form
    {
        private bool isEditing;
        private Models.Tovar _tovar;
        private Form parrentForm;

        public TovarForm(Form parrentForm, Models.Tovar? tovar = null)
        {
            InitializeComponent();
            LoadComboBoxes();
            isEditing = tovar != null;
            _tovar = tovar ?? new Models.Tovar();
            this.parrentForm = parrentForm;


            if (isEditing)
            {
                confirmButton.Text = "Редактировать";
                articleTextBox.Enabled = false;
                LoadDataFromTovar(tovar);
            }
            else { confirmButton.Text = "Добавить"; }

        }

        private void LoadDataFromTovar(Models.Tovar tovar)
        {
            articleTextBox.Text = tovar.Article;
            nameTextBox.Text = tovar.TovarName;
            categoryTextBox.SelectedValue = tovar.Category.Id;
            descriptionTextBox.Text = tovar.Description;
            creatorTextBox.SelectedValue = tovar.Creator.Id;
            supplierTextBox.SelectedValue = tovar.Supplier.Id;
            costTextBox.Text = tovar.Cost.ToString();
            messurmentTextBox.Text = tovar.Messurment.ToString();
            countOnBase.Value = tovar.CountOnBase;
            discount.Value = tovar.CurrentDiscount;
        }

        public void LoadComboBoxes()
        {
            using (var db = new Models.ShoesContext())
            {

                supplierTextBox.DataSource = db.Supliers.ToList();
                supplierTextBox.DisplayMember = "SupplierName";
                supplierTextBox.ValueMember = "Id";

                creatorTextBox.DataSource = db.Creators.ToList();
                creatorTextBox.DisplayMember = "Creator1";
                creatorTextBox.ValueMember = "Id";

                categoryTextBox.DataSource = db.Categories.ToList();
                categoryTextBox.DisplayMember = "Name";
                categoryTextBox.ValueMember = "Id";
            }
        }

        private void costTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void costTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(8))// && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void SaveData()
        {
            _tovar.Article = articleTextBox.Text;
            _tovar.TovarName = nameTextBox.Text;
            _tovar.CategoryId = Convert.ToInt32(categoryTextBox.SelectedValue);
            _tovar.Description = descriptionTextBox.Text;
            _tovar.CreatorId = Convert.ToInt32(creatorTextBox.SelectedValue);
            _tovar.SupplierId = Convert.ToInt32(supplierTextBox.SelectedValue);
            _tovar.Cost = Convert.ToInt32(costTextBox.Text);
            _tovar.Messurment = messurmentTextBox.Text;
            _tovar.CountOnBase = Convert.ToInt32(countOnBase.Value);
            _tovar.CurrentDiscount = Convert.ToInt32((discount.Value));
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveData();
                using (var db = new Models.ShoesContext())
                {
                    _tovar.Category = null!;
                    _tovar.Creator = null!;
                    _tovar.Supplier = null!;
                    if (isEditing) { db.Update(_tovar); }
                    else { db.Add(_tovar); }
                    db.SaveChanges();
                }
                Close();
            }
            catch (Exception ex)
            {
                Helper.PrintError(ex.Message, "Ошибка");
            }

        }

        private void TovarForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            parrentForm.Show();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pickImageButton_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Helper.imagePath);
            string? selectedImage = null;

            openFileDialog1.Filter = "Image|*jpg;*jpeg;*png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedImage = openFileDialog1.FileName;
                Image image = Image.FromFile(selectedImage);
                pictureBox1.Image = image;
                try
                {
                    string name = Path.GetFileName(selectedImage);
                    image.Save(Path.Combine(path, name));
                    _tovar.Photo = name;
                }
                catch(Exception ex)
                {
                    Helper.PrintError(ex.Message, "Ошибка");
                }
            }
        }
    }
}
