namespace Zadanue_2
{
    partial class FormTask4
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInputInstruction;
        private System.Windows.Forms.TextBox txtNumber0;
        private System.Windows.Forms.TextBox txtNumber1;
        private System.Windows.Forms.TextBox txtNumber2;
        private System.Windows.Forms.TextBox txtNumber3;
        private System.Windows.Forms.TextBox txtNumber4;
        private System.Windows.Forms.Button btnCreateArray;
        private System.Windows.Forms.Label lblOriginalArray;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutOriginal;
        private System.Windows.Forms.Label lblReversedArray;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutReversed;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ToolTip toolTip;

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
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInputInstruction = new System.Windows.Forms.Label();
            this.txtNumber0 = new System.Windows.Forms.TextBox();
            this.txtNumber1 = new System.Windows.Forms.TextBox();
            this.txtNumber2 = new System.Windows.Forms.TextBox();
            this.txtNumber3 = new System.Windows.Forms.TextBox();
            this.txtNumber4 = new System.Windows.Forms.TextBox();
            this.btnCreateArray = new System.Windows.Forms.Button();
            this.lblOriginalArray = new System.Windows.Forms.Label();
            this.flowLayoutOriginal = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReversedArray = new System.Windows.Forms.Label();
            this.flowLayoutReversed = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(23, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(265, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Задача 4: Реверс массива";
            // 
            // lblInputInstruction
            // 
            this.lblInputInstruction.AutoSize = true;
            this.lblInputInstruction.Location = new System.Drawing.Point(23, 64);
            this.lblInputInstruction.Name = "lblInputInstruction";
            this.lblInputInstruction.Size = new System.Drawing.Size(160, 16);
            this.lblInputInstruction.TabIndex = 1;
            this.lblInputInstruction.Text = "Введите 5 целых чисел:";
            // 
            // txtNumber0
            // 
            this.txtNumber0.Location = new System.Drawing.Point(23, 96);
            this.txtNumber0.Name = "txtNumber0";
            this.txtNumber0.Size = new System.Drawing.Size(57, 22);
            this.txtNumber0.TabIndex = 2;
            this.txtNumber0.Text = "1";
            this.txtNumber0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber0.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber1
            // 
            this.txtNumber1.Location = new System.Drawing.Point(91, 96);
            this.txtNumber1.Name = "txtNumber1";
            this.txtNumber1.Size = new System.Drawing.Size(57, 22);
            this.txtNumber1.TabIndex = 3;
            this.txtNumber1.Text = "2";
            this.txtNumber1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber2
            // 
            this.txtNumber2.Location = new System.Drawing.Point(160, 96);
            this.txtNumber2.Name = "txtNumber2";
            this.txtNumber2.Size = new System.Drawing.Size(57, 22);
            this.txtNumber2.TabIndex = 4;
            this.txtNumber2.Text = "3";
            this.txtNumber2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber3
            // 
            this.txtNumber3.Location = new System.Drawing.Point(229, 96);
            this.txtNumber3.Name = "txtNumber3";
            this.txtNumber3.Size = new System.Drawing.Size(57, 22);
            this.txtNumber3.TabIndex = 5;
            this.txtNumber3.Text = "4";
            this.txtNumber3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber4
            // 
            this.txtNumber4.Location = new System.Drawing.Point(297, 96);
            this.txtNumber4.Name = "txtNumber4";
            this.txtNumber4.Size = new System.Drawing.Size(57, 22);
            this.txtNumber4.TabIndex = 6;
            this.txtNumber4.Text = "5";
            this.txtNumber4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // btnCreateArray
            // 
            this.btnCreateArray.Location = new System.Drawing.Point(377, 94);
            this.btnCreateArray.Name = "btnCreateArray";
            this.btnCreateArray.Size = new System.Drawing.Size(137, 32);
            this.btnCreateArray.TabIndex = 7;
            this.btnCreateArray.Text = "Создать массив";
            this.btnCreateArray.UseVisualStyleBackColor = true;
            this.btnCreateArray.Click += new System.EventHandler(this.btnCreateArray_Click);
            // 
            // lblOriginalArray
            // 
            this.lblOriginalArray.AutoSize = true;
            this.lblOriginalArray.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOriginalArray.Location = new System.Drawing.Point(23, 149);
            this.lblOriginalArray.Name = "lblOriginalArray";
            this.lblOriginalArray.Size = new System.Drawing.Size(165, 23);
            this.lblOriginalArray.TabIndex = 8;
            this.lblOriginalArray.Text = "Исходный массив:";
            // 
            // flowLayoutOriginal
            // 
            this.flowLayoutOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutOriginal.Location = new System.Drawing.Point(23, 181);
            this.flowLayoutOriginal.Name = "flowLayoutOriginal";
            this.flowLayoutOriginal.Size = new System.Drawing.Size(491, 64);
            this.flowLayoutOriginal.TabIndex = 9;
            // 
            // lblReversedArray
            // 
            this.lblReversedArray.AutoSize = true;
            this.lblReversedArray.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReversedArray.Location = new System.Drawing.Point(23, 267);
            this.lblReversedArray.Name = "lblReversedArray";
            this.lblReversedArray.Size = new System.Drawing.Size(191, 23);
            this.lblReversedArray.TabIndex = 10;
            this.lblReversedArray.Text = "Реверсивный массив:";
            // 
            // flowLayoutReversed
            // 
            this.flowLayoutReversed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutReversed.Location = new System.Drawing.Point(23, 299);
            this.flowLayoutReversed.Name = "flowLayoutReversed";
            this.flowLayoutReversed.Size = new System.Drawing.Size(491, 64);
            this.flowLayoutReversed.TabIndex = 11;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(23, 395);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 32);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(400, 395);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 32);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormTask4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(553, 460);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.flowLayoutReversed);
            this.Controls.Add(this.lblReversedArray);
            this.Controls.Add(this.flowLayoutOriginal);
            this.Controls.Add(this.lblOriginalArray);
            this.Controls.Add(this.btnCreateArray);
            this.Controls.Add(this.txtNumber4);
            this.Controls.Add(this.txtNumber3);
            this.Controls.Add(this.txtNumber2);
            this.Controls.Add(this.txtNumber1);
            this.Controls.Add(this.txtNumber0);
            this.Controls.Add(this.lblInputInstruction);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTask4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача 4: Реверс массива";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}