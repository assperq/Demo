namespace WinForms_Microsoft_10
{
    partial class TovarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TovarForm));
            label1 = new Label();
            nameTextBox = new TextBox();
            label2 = new Label();
            descriptionTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            costTextBox = new TextBox();
            label6 = new Label();
            messurmentTextBox = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            articleTextBox = new TextBox();
            label10 = new Label();
            categoryTextBox = new ComboBox();
            creatorTextBox = new ComboBox();
            supplierTextBox = new ComboBox();
            confirmButton = new Button();
            backButton = new Button();
            countOnBase = new NumericUpDown();
            discount = new NumericUpDown();
            openFileDialog1 = new OpenFileDialog();
            pictureBox1 = new PictureBox();
            pickImageButton = new Button();
            ((System.ComponentModel.ISupportInitialize)countOnBase).BeginInit();
            ((System.ComponentModel.ISupportInitialize)discount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F);
            label1.Location = new Point(33, 69);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 0;
            label1.Text = "Наименование";
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Times New Roman", 9F);
            nameTextBox.Location = new Point(118, 69);
            nameTextBox.MaxLength = 250;
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(144, 21);
            nameTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F);
            label2.Location = new Point(33, 96);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 2;
            label2.Text = "Категория";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Font = new Font("Times New Roman", 9F);
            descriptionTextBox.Location = new Point(118, 123);
            descriptionTextBox.MaxLength = 250;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(144, 21);
            descriptionTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F);
            label3.Location = new Point(33, 123);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 4;
            label3.Text = "Описание";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F);
            label4.Location = new Point(33, 150);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 6;
            label4.Text = "Производитель";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F);
            label5.Location = new Point(33, 180);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 8;
            label5.Text = "Поставщик";
            // 
            // costTextBox
            // 
            costTextBox.Font = new Font("Times New Roman", 9F);
            costTextBox.Location = new Point(118, 204);
            costTextBox.MaxLength = 50;
            costTextBox.Name = "costTextBox";
            costTextBox.Size = new Size(144, 21);
            costTextBox.TabIndex = 11;
            costTextBox.WordWrap = false;
            costTextBox.TextChanged += costTextBox_TextChanged;
            costTextBox.KeyPress += costTextBox_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F);
            label6.Location = new Point(33, 207);
            label6.Name = "label6";
            label6.Size = new Size(32, 15);
            label6.TabIndex = 10;
            label6.Text = "Цена";
            // 
            // messurmentTextBox
            // 
            messurmentTextBox.Font = new Font("Times New Roman", 9F);
            messurmentTextBox.Location = new Point(144, 231);
            messurmentTextBox.MaxLength = 250;
            messurmentTextBox.Name = "messurmentTextBox";
            messurmentTextBox.Size = new Size(118, 21);
            messurmentTextBox.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 9F);
            label7.Location = new Point(33, 234);
            label7.Name = "label7";
            label7.Size = new Size(105, 15);
            label7.TabIndex = 12;
            label7.Text = "Единица измерения";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 9F);
            label8.Location = new Point(30, 261);
            label8.Name = "label8";
            label8.Size = new Size(115, 15);
            label8.TabIndex = 14;
            label8.Text = "Количество на складе";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 9F);
            label9.Location = new Point(33, 288);
            label9.Name = "label9";
            label9.Size = new Size(44, 15);
            label9.TabIndex = 16;
            label9.Text = "Скидка";
            // 
            // articleTextBox
            // 
            articleTextBox.Font = new Font("Times New Roman", 9F);
            articleTextBox.Location = new Point(118, 40);
            articleTextBox.MaxLength = 250;
            articleTextBox.Name = "articleTextBox";
            articleTextBox.Size = new Size(144, 21);
            articleTextBox.TabIndex = 19;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 9F);
            label10.Location = new Point(33, 43);
            label10.Name = "label10";
            label10.Size = new Size(52, 15);
            label10.TabIndex = 18;
            label10.Text = "Артикул";
            // 
            // categoryTextBox
            // 
            categoryTextBox.FormattingEnabled = true;
            categoryTextBox.Location = new Point(118, 94);
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.Size = new Size(144, 23);
            categoryTextBox.TabIndex = 20;
            // 
            // creatorTextBox
            // 
            creatorTextBox.FormattingEnabled = true;
            creatorTextBox.Location = new Point(118, 147);
            creatorTextBox.MaxLength = 250;
            creatorTextBox.Name = "creatorTextBox";
            creatorTextBox.Size = new Size(144, 23);
            creatorTextBox.TabIndex = 21;
            // 
            // supplierTextBox
            // 
            supplierTextBox.FormattingEnabled = true;
            supplierTextBox.Location = new Point(118, 176);
            supplierTextBox.Name = "supplierTextBox";
            supplierTextBox.Size = new Size(144, 23);
            supplierTextBox.TabIndex = 22;
            // 
            // confirmButton
            // 
            confirmButton.Location = new Point(95, 328);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(97, 40);
            confirmButton.TabIndex = 23;
            confirmButton.Text = "button1";
            confirmButton.UseVisualStyleBackColor = true;
            confirmButton.Click += confirmButton_Click;
            // 
            // backButton
            // 
            backButton.Location = new Point(2, 12);
            backButton.Name = "backButton";
            backButton.Size = new Size(75, 23);
            backButton.TabIndex = 24;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // countOnBase
            // 
            countOnBase.Location = new Point(144, 259);
            countOnBase.Name = "countOnBase";
            countOnBase.Size = new Size(120, 23);
            countOnBase.TabIndex = 25;
            // 
            // discount
            // 
            discount.Location = new Point(118, 288);
            discount.Name = "discount";
            discount.Size = new Size(144, 23);
            discount.TabIndex = 26;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(318, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(134, 104);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // pickImageButton
            // 
            pickImageButton.Location = new Point(318, 163);
            pickImageButton.Name = "pickImageButton";
            pickImageButton.Size = new Size(134, 23);
            pickImageButton.TabIndex = 28;
            pickImageButton.Text = "Выбрать фото";
            pickImageButton.UseVisualStyleBackColor = true;
            pickImageButton.Click += pickImageButton_Click;
            // 
            // TovarForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 406);
            Controls.Add(pickImageButton);
            Controls.Add(pictureBox1);
            Controls.Add(discount);
            Controls.Add(countOnBase);
            Controls.Add(backButton);
            Controls.Add(confirmButton);
            Controls.Add(supplierTextBox);
            Controls.Add(creatorTextBox);
            Controls.Add(categoryTextBox);
            Controls.Add(articleTextBox);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(messurmentTextBox);
            Controls.Add(label7);
            Controls.Add(costTextBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(descriptionTextBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nameTextBox);
            Controls.Add(label1);
            Name = "TovarForm";
            Text = "TovarForm";
            FormClosing += TovarForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)countOnBase).EndInit();
            ((System.ComponentModel.ISupportInitialize)discount).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nameTextBox;
        private Label label2;
        private TextBox descriptionTextBox;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox costTextBox;
        private Label label6;
        private TextBox messurmentTextBox;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox articleTextBox;
        private Label label10;
        private ComboBox categoryTextBox;
        private ComboBox creatorTextBox;
        private ComboBox supplierTextBox;
        private Button confirmButton;
        private Button backButton;
        private NumericUpDown countOnBase;
        private NumericUpDown discount;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
        private Button pickImageButton;
    }
}