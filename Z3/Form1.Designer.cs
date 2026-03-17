namespace Z3
{
    partial class y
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
            this.label1 = new System.Windows.Forms.Label();
            this.inputX = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.inputY = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textResult = new System.Windows.Forms.Label();
            this.buttonResult = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(216, 264);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "(5 *";
            // 
            // inputX
            // 
            this.inputX.Location = new System.Drawing.Point(245, 261);
            this.inputX.Name = "inputX";
            this.inputX.Size = new System.Drawing.Size(20, 20);
            this.inputX.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(271, 264);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "– 3 *";
            // 
            // inputY
            // 
            this.inputY.Location = new System.Drawing.Point(305, 261);
            this.inputY.Name = "inputY";
            this.inputY.Size = new System.Drawing.Size(20, 20);
            this.inputY.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(331, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "y) * 2";
            // 
            // textResult
            // 
            this.textResult.AutoSize = true;
            this.textResult.Location = new System.Drawing.Point(394, 264);
            this.textResult.Name = "textResult";
            this.textResult.Size = new System.Drawing.Size(13, 13);
            this.textResult.TabIndex = 5;
            this.textResult.Text = "0";
            // 
            // buttonResult
            // 
            this.buttonResult.Location = new System.Drawing.Point(368, 261);
            this.buttonResult.Name = "buttonResult";
            this.buttonResult.Size = new System.Drawing.Size(20, 20);
            this.buttonResult.TabIndex = 6;
            this.buttonResult.Text = "=";
            this.buttonResult.UseVisualStyleBackColor = true;
            this.buttonResult.Click += new System.EventHandler(this.buttonResult_Click);
            // 
            // y
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 591);
            this.Controls.Add(this.buttonResult);
            this.Controls.Add(this.textResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.inputY);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.inputX);
            this.Controls.Add(this.label1);
            this.Name = "y";
            this.Text = "Egor (Z3)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox inputX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox inputY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label textResult;
        private System.Windows.Forms.Button buttonResult;
    }
}

