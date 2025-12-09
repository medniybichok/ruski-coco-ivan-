namespace ruski_coco__ivan_
{
    partial class UserControl1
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label brandLabel;
            System.Windows.Forms.Label horsepowerLabel;
            System.Windows.Forms.Label iDLabel;
            System.Windows.Forms.Label mileageLabel;
            System.Windows.Forms.Label modelLabel;
            System.Windows.Forms.Label priceLabel;
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.motorbikes_ivanBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.brandLabel1 = new System.Windows.Forms.Label();
            this.horsepowerLabel1 = new System.Windows.Forms.Label();
            this.iDLabel1 = new System.Windows.Forms.Label();
            this.mileageLabel1 = new System.Windows.Forms.Label();
            this.modelLabel1 = new System.Windows.Forms.Label();
            this.priceLabel1 = new System.Windows.Forms.Label();
            brandLabel = new System.Windows.Forms.Label();
            horsepowerLabel = new System.Windows.Forms.Label();
            iDLabel = new System.Windows.Forms.Label();
            mileageLabel = new System.Windows.Forms.Label();
            modelLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorbikes_ivanBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            brandLabel.Location = new System.Drawing.Point(43, 259);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new System.Drawing.Size(93, 18);
            brandLabel.TabIndex = 2;
            brandLabel.Text = "Brand:";
            brandLabel.Click += new System.EventHandler(this.brandLabel_Click_1);
            // 
            // horsepowerLabel
            // 
            horsepowerLabel.AutoSize = true;
            horsepowerLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            horsepowerLabel.Location = new System.Drawing.Point(47, 309);
            horsepowerLabel.Name = "horsepowerLabel";
            horsepowerLabel.Size = new System.Drawing.Size(180, 18);
            horsepowerLabel.TabIndex = 4;
            horsepowerLabel.Text = "Horsepower:";
            // 
            // iDLabel
            // 
            iDLabel.AutoSize = true;
            iDLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            iDLabel.Location = new System.Drawing.Point(43, 213);
            iDLabel.Name = "iDLabel";
            iDLabel.Size = new System.Drawing.Size(41, 18);
            iDLabel.TabIndex = 6;
            iDLabel.Text = "ID:";
            // 
            // mileageLabel
            // 
            mileageLabel.AutoSize = true;
            mileageLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            mileageLabel.Location = new System.Drawing.Point(47, 337);
            mileageLabel.Name = "mileageLabel";
            mileageLabel.Size = new System.Drawing.Size(125, 18);
            mileageLabel.TabIndex = 8;
            mileageLabel.Text = "Mileage:";
            // 
            // modelLabel
            // 
            modelLabel.AutoSize = true;
            modelLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            modelLabel.Location = new System.Drawing.Point(43, 236);
            modelLabel.Name = "modelLabel";
            modelLabel.Size = new System.Drawing.Size(96, 18);
            modelLabel.TabIndex = 10;
            modelLabel.Text = "Model:";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            priceLabel.Location = new System.Drawing.Point(47, 286);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(86, 18);
            priceLabel.TabIndex = 12;
            priceLabel.Text = "Price:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.pictureBox1.Location = new System.Drawing.Point(33, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(296, 165);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // motorbikes_ivanBindingSource
            // 
            this.motorbikes_ivanBindingSource.DataSource = typeof(ruski_coco__ivan_.folderformodel.motorbikes_ivan);
            // 
            // brandLabel1
            // 
            this.brandLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "Brand", true));
            this.brandLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandLabel1.Location = new System.Drawing.Point(232, 309);
            this.brandLabel1.Name = "brandLabel1";
            this.brandLabel1.Size = new System.Drawing.Size(100, 23);
            this.brandLabel1.TabIndex = 3;
            this.brandLabel1.Text = "label1";
            // 
            // horsepowerLabel1
            // 
            this.horsepowerLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "Horsepower", true));
            this.horsepowerLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.horsepowerLabel1.Location = new System.Drawing.Point(139, 236);
            this.horsepowerLabel1.Name = "horsepowerLabel1";
            this.horsepowerLabel1.Size = new System.Drawing.Size(100, 23);
            this.horsepowerLabel1.TabIndex = 5;
            this.horsepowerLabel1.Text = "label1";
            // 
            // iDLabel1
            // 
            this.iDLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "ID", true));
            this.iDLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iDLabel1.Location = new System.Drawing.Point(85, 213);
            this.iDLabel1.Name = "iDLabel1";
            this.iDLabel1.Size = new System.Drawing.Size(100, 23);
            this.iDLabel1.TabIndex = 7;
            this.iDLabel1.Text = "label1";
            // 
            // mileageLabel1
            // 
            this.mileageLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "Mileage", true));
            this.mileageLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mileageLabel1.Location = new System.Drawing.Point(177, 337);
            this.mileageLabel1.Name = "mileageLabel1";
            this.mileageLabel1.Size = new System.Drawing.Size(100, 23);
            this.mileageLabel1.TabIndex = 9;
            this.mileageLabel1.Text = "label1";
            // 
            // modelLabel1
            // 
            this.modelLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "Model", true));
            this.modelLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelLabel1.Location = new System.Drawing.Point(139, 259);
            this.modelLabel1.Name = "modelLabel1";
            this.modelLabel1.Size = new System.Drawing.Size(100, 23);
            this.modelLabel1.TabIndex = 11;
            this.modelLabel1.Text = "label1";
            // 
            // priceLabel1
            // 
            this.priceLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.motorbikes_ivanBindingSource, "Price", true));
            this.priceLabel1.Font = new System.Drawing.Font("Goudy Stout", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.priceLabel1.Location = new System.Drawing.Point(139, 286);
            this.priceLabel1.Name = "priceLabel1";
            this.priceLabel1.Size = new System.Drawing.Size(100, 23);
            this.priceLabel1.TabIndex = 13;
            this.priceLabel1.Text = "label1";
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(priceLabel);
            this.Controls.Add(this.priceLabel1);
            this.Controls.Add(modelLabel);
            this.Controls.Add(this.modelLabel1);
            this.Controls.Add(mileageLabel);
            this.Controls.Add(this.mileageLabel1);
            this.Controls.Add(iDLabel);
            this.Controls.Add(this.iDLabel1);
            this.Controls.Add(horsepowerLabel);
            this.Controls.Add(this.horsepowerLabel1);
            this.Controls.Add(brandLabel);
            this.Controls.Add(this.brandLabel1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(367, 395);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorbikes_ivanBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.BindingSource motorbikes_ivanBindingSource;
        private System.Windows.Forms.Label brandLabel1;
        private System.Windows.Forms.Label horsepowerLabel1;
        private System.Windows.Forms.Label iDLabel1;
        private System.Windows.Forms.Label mileageLabel1;
        private System.Windows.Forms.Label modelLabel1;
        private System.Windows.Forms.Label priceLabel1;
    }
}
