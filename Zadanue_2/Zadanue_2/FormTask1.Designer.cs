namespace Zadanue_2
{
    partial class FormTask1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Panel panelInputs;
        private System.Windows.Forms.TextBox txtNumber0;
        private System.Windows.Forms.TextBox txtNumber1;
        private System.Windows.Forms.TextBox txtNumber2;
        private System.Windows.Forms.TextBox txtNumber3;
        private System.Windows.Forms.TextBox txtNumber4;
        private System.Windows.Forms.TextBox txtNumber5;
        private System.Windows.Forms.TextBox txtNumber6;
        private System.Windows.Forms.TextBox txtNumber7;
        private System.Windows.Forms.TextBox txtNumber8;
        private System.Windows.Forms.TextBox txtNumber9;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.panelInputs = new System.Windows.Forms.Panel();
            this.txtNumber0 = new System.Windows.Forms.TextBox();
            this.txtNumber1 = new System.Windows.Forms.TextBox();
            this.txtNumber2 = new System.Windows.Forms.TextBox();
            this.txtNumber3 = new System.Windows.Forms.TextBox();
            this.txtNumber4 = new System.Windows.Forms.TextBox();
            this.txtNumber5 = new System.Windows.Forms.TextBox();
            this.txtNumber6 = new System.Windows.Forms.TextBox();
            this.txtNumber7 = new System.Windows.Forms.TextBox();
            this.txtNumber8 = new System.Windows.Forms.TextBox();
            this.txtNumber9 = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelInputs.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Задача 1: Сумма элементов массива";

            // lblInstruction
            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Location = new System.Drawing.Point(20, 60);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(162, 15);
            this.lblInstruction.TabIndex = 1;
            this.lblInstruction.Text = "Введите 10 целых чисел:";

            // panelInputs
            this.panelInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelInputs.Controls.Add(this.txtNumber0);
            this.panelInputs.Controls.Add(this.txtNumber1);
            this.panelInputs.Controls.Add(this.txtNumber2);
            this.panelInputs.Controls.Add(this.txtNumber3);
            this.panelInputs.Controls.Add(this.txtNumber4);
            this.panelInputs.Controls.Add(this.txtNumber5);
            this.panelInputs.Controls.Add(this.txtNumber6);
            this.panelInputs.Controls.Add(this.txtNumber7);
            this.panelInputs.Controls.Add(this.txtNumber8);
            this.panelInputs.Controls.Add(this.txtNumber9);
            this.panelInputs.Location = new System.Drawing.Point(20, 90);
            this.panelInputs.Name = "panelInputs";
            this.panelInputs.Size = new System.Drawing.Size(400, 100);
            this.panelInputs.TabIndex = 2;

            // txtNumber0
            this.txtNumber0.Location = new System.Drawing.Point(10, 15);
            this.txtNumber0.Name = "txtNumber0";
            this.txtNumber0.Size = new System.Drawing.Size(50, 23);
            this.txtNumber0.TabIndex = 0;
            this.txtNumber0.Text = "0";
            this.txtNumber0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber1
            this.txtNumber1.Location = new System.Drawing.Point(70, 15);
            this.txtNumber1.Name = "txtNumber1";
            this.txtNumber1.Size = new System.Drawing.Size(50, 23);
            this.txtNumber1.TabIndex = 1;
            this.txtNumber1.Text = "0";
            this.txtNumber1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber2
            this.txtNumber2.Location = new System.Drawing.Point(130, 15);
            this.txtNumber2.Name = "txtNumber2";
            this.txtNumber2.Size = new System.Drawing.Size(50, 23);
            this.txtNumber2.TabIndex = 2;
            this.txtNumber2.Text = "0";
            this.txtNumber2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber3
            this.txtNumber3.Location = new System.Drawing.Point(190, 15);
            this.txtNumber3.Name = "txtNumber3";
            this.txtNumber3.Size = new System.Drawing.Size(50, 23);
            this.txtNumber3.TabIndex = 3;
            this.txtNumber3.Text = "0";
            this.txtNumber3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber4
            this.txtNumber4.Location = new System.Drawing.Point(250, 15);
            this.txtNumber4.Name = "txtNumber4";
            this.txtNumber4.Size = new System.Drawing.Size(50, 23);
            this.txtNumber4.TabIndex = 4;
            this.txtNumber4.Text = "0";
            this.txtNumber4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber5
            this.txtNumber5.Location = new System.Drawing.Point(310, 15);
            this.txtNumber5.Name = "txtNumber5";
            this.txtNumber5.Size = new System.Drawing.Size(50, 23);
            this.txtNumber5.TabIndex = 5;
            this.txtNumber5.Text = "0";
            this.txtNumber5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber6
            this.txtNumber6.Location = new System.Drawing.Point(10, 50);
            this.txtNumber6.Name = "txtNumber6";
            this.txtNumber6.Size = new System.Drawing.Size(50, 23);
            this.txtNumber6.TabIndex = 6;
            this.txtNumber6.Text = "0";
            this.txtNumber6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber7
            this.txtNumber7.Location = new System.Drawing.Point(70, 50);
            this.txtNumber7.Name = "txtNumber7";
            this.txtNumber7.Size = new System.Drawing.Size(50, 23);
            this.txtNumber7.TabIndex = 7;
            this.txtNumber7.Text = "0";
            this.txtNumber7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber8
            this.txtNumber8.Location = new System.Drawing.Point(130, 50);
            this.txtNumber8.Name = "txtNumber8";
            this.txtNumber8.Size = new System.Drawing.Size(50, 23);
            this.txtNumber8.TabIndex = 8;
            this.txtNumber8.Text = "0";
            this.txtNumber8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // txtNumber9
            this.txtNumber9.Location = new System.Drawing.Point(190, 50);
            this.txtNumber9.Name = "txtNumber9";
            this.txtNumber9.Size = new System.Drawing.Size(50, 23);
            this.txtNumber9.TabIndex = 9;
            this.txtNumber9.Text = "0";
            this.txtNumber9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(150, 200);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 30);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "Вычислить сумму";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // lblResult
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(20, 250);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(360, 30);
            this.lblResult.TabIndex = 11;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(80, 290);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(180, 290);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // FormTask1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 341);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.panelInputs);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTask1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача 1: Сумма элементов массива";
            this.panelInputs.ResumeLayout(false);
            this.panelInputs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}