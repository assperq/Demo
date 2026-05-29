using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinForms_Microsoft_10.Models;

namespace WinForms_Microsoft_10
{
    public partial class TovarCard : UserControl
    {
        public TovarCard(Models.Tovar tovar, Form parrentForm)
        {
            InitializeComponent();

            categoryLabel.Text = tovar.Category.Name.ToString();
            nameLabel.Text = tovar.TovarName.ToString();
            descriptionLabel.Text = "Описание товара:" + tovar.Description.ToString();
            creator.Text = "Производитель: " + tovar.Creator.Creator1.ToString();
            supplierLabel.Text = "Поставщик: " + tovar.Supplier.SupplierName.ToString();
            costLabel.Text = "Цена: " + tovar.Cost.ToString();
            messurmentLabel.Text = "Единица измерения: " + tovar.Messurment.ToString();
            countOnBaseLabel.Text = "Количество на складе: " + tovar.CurrentDiscount.ToString();

            if (tovar.Photo != null)
            {
                pictureBox1.ImageLocation = Helper.imagePath + tovar.Photo;
            }

            if ((Roles)CurrentUser.user.Role == Roles.Unotirized)
            {
                currentCountLabel.Visible = false;
            }
            else
            {
                currentCountLabel.Text = tovar.CurrentDiscount.ToString() + "%";
                if (tovar.CurrentDiscount > 15)
                {
                    currentCountLabel.BackColor = ColorTranslator.FromHtml("#2E8B57");
                }
            }

            this.Click += (sender, e) =>
            {
                if ((Roles)CurrentUser.user.Role == Roles.Administrator)
                {
                    TovarForm form = new TovarForm(parrentForm, tovar);
                    form.Show();
                    parrentForm.Hide();
                }
            };

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
    }
}
