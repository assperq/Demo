namespace WinForms_Microsoft_10
{
    partial class TovarCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TovarCard));
            categoryLabel = new Label();
            pictureBox1 = new PictureBox();
            nameLabel = new Label();
            label1 = new Label();
            descriptionLabel = new Label();
            creator = new Label();
            supplierLabel = new Label();
            costLabel = new Label();
            messurmentLabel = new Label();
            countOnBaseLabel = new Label();
            currentCountLabel = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            categoryLabel.Location = new Point(157, 13);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(97, 15);
            categoryLabel.TabIndex = 0;
            categoryLabel.Text = "Категория товара";
            categoryLabel.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(138, 158);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            nameLabel.Location = new Point(277, 13);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(116, 15);
            nameLabel.TabIndex = 2;
            nameLabel.Text = "Наименование товара";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(262, 13);
            label1.Name = "label1";
            label1.Size = new Size(9, 15);
            label1.TabIndex = 3;
            label1.Text = "|";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoEllipsis = true;
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            descriptionLabel.Location = new Point(157, 38);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(95, 15);
            descriptionLabel.TabIndex = 4;
            descriptionLabel.Text = "Описание товара:";
            // 
            // creator
            // 
            creator.AutoSize = true;
            creator.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            creator.Location = new Point(157, 62);
            creator.Name = "creator";
            creator.Size = new Size(89, 15);
            creator.TabIndex = 5;
            creator.Text = "Производитель:";
            // 
            // supplierLabel
            // 
            supplierLabel.AutoSize = true;
            supplierLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            supplierLabel.Location = new Point(157, 86);
            supplierLabel.Name = "supplierLabel";
            supplierLabel.Size = new Size(67, 15);
            supplierLabel.TabIndex = 6;
            supplierLabel.Text = "Поставщик:";
            supplierLabel.Click += label3_Click;
            // 
            // costLabel
            // 
            costLabel.AutoSize = true;
            costLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            costLabel.Location = new Point(157, 110);
            costLabel.Name = "costLabel";
            costLabel.Size = new Size(35, 15);
            costLabel.TabIndex = 7;
            costLabel.Text = "Цена:";
            // 
            // messurmentLabel
            // 
            messurmentLabel.AutoSize = true;
            messurmentLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            messurmentLabel.Location = new Point(157, 132);
            messurmentLabel.Name = "messurmentLabel";
            messurmentLabel.Size = new Size(108, 15);
            messurmentLabel.TabIndex = 8;
            messurmentLabel.Text = "Единица измерения:";
            // 
            // countOnBaseLabel
            // 
            countOnBaseLabel.AutoSize = true;
            countOnBaseLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            countOnBaseLabel.Location = new Point(157, 156);
            countOnBaseLabel.Name = "countOnBaseLabel";
            countOnBaseLabel.Size = new Size(118, 15);
            countOnBaseLabel.TabIndex = 9;
            countOnBaseLabel.Text = "Количество на складе:";
            // 
            // currentCountLabel
            // 
            currentCountLabel.Enabled = false;
            currentCountLabel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            currentCountLabel.Location = new Point(578, 14);
            currentCountLabel.Name = "currentCountLabel";
            currentCountLabel.Size = new Size(140, 158);
            currentCountLabel.TabIndex = 10;
            currentCountLabel.Text = "Действущая скидка";
            currentCountLabel.UseVisualStyleBackColor = true;
            // 
            // TovarCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(currentCountLabel);
            Controls.Add(countOnBaseLabel);
            Controls.Add(messurmentLabel);
            Controls.Add(costLabel);
            Controls.Add(supplierLabel);
            Controls.Add(creator);
            Controls.Add(descriptionLabel);
            Controls.Add(label1);
            Controls.Add(nameLabel);
            Controls.Add(pictureBox1);
            Controls.Add(categoryLabel);
            Margin = new Padding(10);
            Name = "TovarCard";
            Size = new Size(741, 189);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label categoryLabel;
        private PictureBox pictureBox1;
        private Label nameLabel;
        private Label label1;
        private Label descriptionLabel;
        private Label creator;
        private Label supplierLabel;
        private Label costLabel;
        private Label messurmentLabel;
        private Label countOnBaseLabel;
        private Button currentCountLabel;
    }
}
