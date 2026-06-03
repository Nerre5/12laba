namespace WindowsForms_Praktika_12_V3
{
    partial class Form1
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonGrayCircle = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonDrawRed = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.numEllipseRadius = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEllipseRadius)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(105, 11);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(533, 358);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // buttonOpen
            // 
            this.buttonOpen.Location = new System.Drawing.Point(11, 11);
            this.buttonOpen.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(90, 32);
            this.buttonOpen.TabIndex = 1;
            this.buttonOpen.Text = "Открыть";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(11, 47);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(90, 32);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonGrayCircle
            // 
            this.buttonGrayCircle.Location = new System.Drawing.Point(11, 191);
            this.buttonGrayCircle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonGrayCircle.Name = "buttonGrayCircle";
            this.buttonGrayCircle.Size = new System.Drawing.Size(90, 57);
            this.buttonGrayCircle.TabIndex = 3;
            this.buttonGrayCircle.Text = "Наложить серый эллипс";
            this.buttonGrayCircle.UseVisualStyleBackColor = true;
            this.buttonGrayCircle.Click += new System.EventHandler(this.buttonGrayCircle_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(11, 313);
            this.buttonReset.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(90, 32);
            this.buttonReset.TabIndex = 4;
            this.buttonReset.Text = "Сбросить";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonDrawRed
            // 
            this.buttonDrawRed.Location = new System.Drawing.Point(11, 252);
            this.buttonDrawRed.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonDrawRed.Name = "buttonDrawRed";
            this.buttonDrawRed.Size = new System.Drawing.Size(90, 57);
            this.buttonDrawRed.TabIndex = 5;
            this.buttonDrawRed.Text = "Наложить красный контур";
            this.buttonDrawRed.UseVisualStyleBackColor = true;
            this.buttonDrawRed.Click += new System.EventHandler(this.buttonDrawRed_Click);
            // 
            // labelInfo
            // 
            this.labelInfo.Location = new System.Drawing.Point(102, 371);
            this.labelInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(447, 63);
            this.labelInfo.TabIndex = 6;
            this.labelInfo.Click += new System.EventHandler(this.labelInfo_Click);
            // 
            // numEllipseRadius
            // 
            this.numEllipseRadius.ForeColor = System.Drawing.SystemColors.WindowText;
            this.numEllipseRadius.Location = new System.Drawing.Point(11, 349);
            this.numEllipseRadius.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numEllipseRadius.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numEllipseRadius.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numEllipseRadius.Name = "numEllipseRadius";
            this.numEllipseRadius.Size = new System.Drawing.Size(90, 20);
            this.numEllipseRadius.TabIndex = 7;
            this.numEllipseRadius.Tag = "Радиус эллипса:";
            this.numEllipseRadius.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numEllipseRadius.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(649, 447);
            this.Controls.Add(this.numEllipseRadius);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.buttonDrawRed);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonGrayCircle);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonOpen);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Фоторедактор";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEllipseRadius)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonGrayCircle;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonDrawRed;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.NumericUpDown numEllipseRadius;
    }
}

