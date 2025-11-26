namespace UdilovIA_01_01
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtBelki = new System.Windows.Forms.TextBox();
            this.txtUglevodi = new System.Windows.Forms.TextBox();
            this.txtZiri = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCalcul = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.btnCalcul2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(214, 23);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(140, 20);
            this.txtName.TabIndex = 0;
            // 
            // txtBelki
            // 
            this.txtBelki.Location = new System.Drawing.Point(214, 59);
            this.txtBelki.Name = "txtBelki";
            this.txtBelki.Size = new System.Drawing.Size(140, 20);
            this.txtBelki.TabIndex = 1;
            // 
            // txtUglevodi
            // 
            this.txtUglevodi.Location = new System.Drawing.Point(214, 101);
            this.txtUglevodi.Name = "txtUglevodi";
            this.txtUglevodi.Size = new System.Drawing.Size(140, 20);
            this.txtUglevodi.TabIndex = 2;
            // 
            // txtZiri
            // 
            this.txtZiri.Location = new System.Drawing.Point(214, 142);
            this.txtZiri.Name = "txtZiri";
            this.txtZiri.Size = new System.Drawing.Size(140, 20);
            this.txtZiri.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Название";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Белки";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Углеводы";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 142);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Жиры";
            // 
            // btnCalcul
            // 
            this.btnCalcul.Location = new System.Drawing.Point(404, 23);
            this.btnCalcul.Name = "btnCalcul";
            this.btnCalcul.Size = new System.Drawing.Size(120, 23);
            this.btnCalcul.TabIndex = 9;
            this.btnCalcul.Text = "С жирами";
            this.btnCalcul.UseVisualStyleBackColor = true;
            this.btnCalcul.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(404, 56);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 23);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.Location = new System.Drawing.Point(12, 187);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(623, 251);
            this.listBoxResults.TabIndex = 11;
            // 
            // btnCalcul2
            // 
            this.btnCalcul2.Location = new System.Drawing.Point(404, 91);
            this.btnCalcul2.Name = "btnCalcul2";
            this.btnCalcul2.Size = new System.Drawing.Size(120, 23);
            this.btnCalcul2.TabIndex = 12;
            this.btnCalcul2.Text = "Без жиров";
            this.btnCalcul2.UseVisualStyleBackColor = true;
            this.btnCalcul2.Click += new System.EventHandler(this.btnCalcul2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 450);
            this.Controls.Add(this.btnCalcul2);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalcul);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtZiri);
            this.Controls.Add(this.txtUglevodi);
            this.Controls.Add(this.txtBelki);
            this.Controls.Add(this.txtName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtBelki;
        private System.Windows.Forms.TextBox txtUglevodi;
        private System.Windows.Forms.TextBox txtZiri;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCalcul;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.Button btnCalcul2;
    }
}

