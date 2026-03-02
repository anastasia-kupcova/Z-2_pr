namespace Zadanue_2
{
    partial class FormTask6
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInputInstruction;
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
        private System.Windows.Forms.Button btnCreateArray;
        private System.Windows.Forms.Label lblArray;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutArray;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.ListBox listBoxResults;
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
            this.txtNumber5 = new System.Windows.Forms.TextBox();
            this.txtNumber6 = new System.Windows.Forms.TextBox();
            this.txtNumber7 = new System.Windows.Forms.TextBox();
            this.txtNumber8 = new System.Windows.Forms.TextBox();
            this.txtNumber9 = new System.Windows.Forms.TextBox();
            this.btnCreateArray = new System.Windows.Forms.Button();
            this.lblArray = new System.Windows.Forms.Label();
            this.flowLayoutArray = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(23, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(311, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Задача 6: Подсчет дубликатов";
            // 
            // lblInputInstruction
            // 
            this.lblInputInstruction.AutoSize = true;
            this.lblInputInstruction.Location = new System.Drawing.Point(23, 64);
            this.lblInputInstruction.Name = "lblInputInstruction";
            this.lblInputInstruction.Size = new System.Drawing.Size(167, 16);
            this.lblInputInstruction.TabIndex = 1;
            this.lblInputInstruction.Text = "Введите 10 целых чисел:";
            // 
            // txtNumber0
            // 
            this.txtNumber0.Location = new System.Drawing.Point(23, 96);
            this.txtNumber0.Name = "txtNumber0";
            this.txtNumber0.Size = new System.Drawing.Size(51, 22);
            this.txtNumber0.TabIndex = 2;
            this.txtNumber0.Text = "1";
            this.txtNumber0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber0.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber1
            // 
            this.txtNumber1.Location = new System.Drawing.Point(80, 96);
            this.txtNumber1.Name = "txtNumber1";
            this.txtNumber1.Size = new System.Drawing.Size(51, 22);
            this.txtNumber1.TabIndex = 3;
            this.txtNumber1.Text = "2";
            this.txtNumber1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber2
            // 
            this.txtNumber2.Location = new System.Drawing.Point(137, 96);
            this.txtNumber2.Name = "txtNumber2";
            this.txtNumber2.Size = new System.Drawing.Size(51, 22);
            this.txtNumber2.TabIndex = 4;
            this.txtNumber2.Text = "3";
            this.txtNumber2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber3
            // 
            this.txtNumber3.Location = new System.Drawing.Point(194, 96);
            this.txtNumber3.Name = "txtNumber3";
            this.txtNumber3.Size = new System.Drawing.Size(51, 22);
            this.txtNumber3.TabIndex = 5;
            this.txtNumber3.Text = "2";
            this.txtNumber3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber4
            // 
            this.txtNumber4.Location = new System.Drawing.Point(251, 96);
            this.txtNumber4.Name = "txtNumber4";
            this.txtNumber4.Size = new System.Drawing.Size(51, 22);
            this.txtNumber4.TabIndex = 6;
            this.txtNumber4.Text = "1";
            this.txtNumber4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber5
            // 
            this.txtNumber5.Location = new System.Drawing.Point(309, 96);
            this.txtNumber5.Name = "txtNumber5";
            this.txtNumber5.Size = new System.Drawing.Size(51, 22);
            this.txtNumber5.TabIndex = 7;
            this.txtNumber5.Text = "4";
            this.txtNumber5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber6
            // 
            this.txtNumber6.Location = new System.Drawing.Point(366, 96);
            this.txtNumber6.Name = "txtNumber6";
            this.txtNumber6.Size = new System.Drawing.Size(51, 22);
            this.txtNumber6.TabIndex = 8;
            this.txtNumber6.Text = "5";
            this.txtNumber6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber7
            // 
            this.txtNumber7.Location = new System.Drawing.Point(423, 96);
            this.txtNumber7.Name = "txtNumber7";
            this.txtNumber7.Size = new System.Drawing.Size(51, 22);
            this.txtNumber7.TabIndex = 9;
            this.txtNumber7.Text = "2";
            this.txtNumber7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber7.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber8
            // 
            this.txtNumber8.Location = new System.Drawing.Point(480, 96);
            this.txtNumber8.Name = "txtNumber8";
            this.txtNumber8.Size = new System.Drawing.Size(51, 22);
            this.txtNumber8.TabIndex = 10;
            this.txtNumber8.Text = "3";
            this.txtNumber8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber8.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // txtNumber9
            // 
            this.txtNumber9.Location = new System.Drawing.Point(537, 96);
            this.txtNumber9.Name = "txtNumber9";
            this.txtNumber9.Size = new System.Drawing.Size(51, 22);
            this.txtNumber9.TabIndex = 11;
            this.txtNumber9.Text = "1";
            this.txtNumber9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNumber9.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumber_KeyPress);
            // 
            // btnCreateArray
            // 
            this.btnCreateArray.Location = new System.Drawing.Point(606, 94);
            this.btnCreateArray.Name = "btnCreateArray";
            this.btnCreateArray.Size = new System.Drawing.Size(137, 32);
            this.btnCreateArray.TabIndex = 12;
            this.btnCreateArray.Text = "Создать массив";
            this.btnCreateArray.UseVisualStyleBackColor = true;
            this.btnCreateArray.Click += new System.EventHandler(this.btnCreateArray_Click);
            // 
            // lblArray
            // 
            this.lblArray.AutoSize = true;
            this.lblArray.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblArray.Location = new System.Drawing.Point(23, 139);
            this.lblArray.Name = "lblArray";
            this.lblArray.Size = new System.Drawing.Size(77, 23);
            this.lblArray.TabIndex = 13;
            this.lblArray.Text = "Массив:";
            // 
            // flowLayoutArray
            // 
            this.flowLayoutArray.AutoScroll = true;
            this.flowLayoutArray.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutArray.Location = new System.Drawing.Point(23, 171);
            this.flowLayoutArray.Name = "flowLayoutArray";
            this.flowLayoutArray.Size = new System.Drawing.Size(720, 64);
            this.flowLayoutArray.TabIndex = 14;
            // 
            // groupBoxResults
            // 
            this.groupBoxResults.Controls.Add(this.listBoxResults);
            this.groupBoxResults.Location = new System.Drawing.Point(23, 256);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(720, 160);
            this.groupBoxResults.TabIndex = 15;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результаты подсчета";
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.ItemHeight = 16;
            this.listBoxResults.Location = new System.Drawing.Point(11, 27);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(697, 116);
            this.listBoxResults.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(23, 437);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 32);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(629, 437);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 32);
            this.btnClose.TabIndex = 19;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormTask6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 492);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.flowLayoutArray);
            this.Controls.Add(this.lblArray);
            this.Controls.Add(this.btnCreateArray);
            this.Controls.Add(this.txtNumber9);
            this.Controls.Add(this.txtNumber8);
            this.Controls.Add(this.txtNumber7);
            this.Controls.Add(this.txtNumber6);
            this.Controls.Add(this.txtNumber5);
            this.Controls.Add(this.txtNumber4);
            this.Controls.Add(this.txtNumber3);
            this.Controls.Add(this.txtNumber2);
            this.Controls.Add(this.txtNumber1);
            this.Controls.Add(this.txtNumber0);
            this.Controls.Add(this.lblInputInstruction);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTask6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача 6: Подсчет дубликатов";
            this.groupBoxResults.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}