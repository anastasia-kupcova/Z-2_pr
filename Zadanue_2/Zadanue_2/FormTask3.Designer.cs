namespace Zadanue_2
{
    partial class FormTask3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
        private System.Windows.Forms.GroupBox groupBoxCount;
        private System.Windows.Forms.Label lblEvenCount;
        private System.Windows.Forms.Label lblOddCount;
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
            this.btnGenerate = new System.Windows.Forms.Button();
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBoxCount = new System.Windows.Forms.GroupBox();
            this.lblEvenCount = new System.Windows.Forms.Label();
            this.lblOddCount = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxCount.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(23, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(386, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Задача 3: Подсчет четных и нечетных";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(23, 64);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(171, 32);
            this.btnGenerate.TabIndex = 1;
            this.btnGenerate.Text = "Сгенерировать массив";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // flowLayoutPanel
            // 
            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel.Location = new System.Drawing.Point(23, 117);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(640, 107);
            this.flowLayoutPanel.TabIndex = 2;
            // 
            // groupBoxCount
            // 
            this.groupBoxCount.Controls.Add(this.lblEvenCount);
            this.groupBoxCount.Controls.Add(this.lblOddCount);
            this.groupBoxCount.Location = new System.Drawing.Point(23, 245);
            this.groupBoxCount.Name = "groupBoxCount";
            this.groupBoxCount.Size = new System.Drawing.Size(343, 85);
            this.groupBoxCount.TabIndex = 3;
            this.groupBoxCount.TabStop = false;
            this.groupBoxCount.Text = "Результат подсчета";
            // 
            // lblEvenCount
            // 
            this.lblEvenCount.AutoSize = true;
            this.lblEvenCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEvenCount.ForeColor = System.Drawing.Color.Green;
            this.lblEvenCount.Location = new System.Drawing.Point(11, 27);
            this.lblEvenCount.Name = "lblEvenCount";
            this.lblEvenCount.Size = new System.Drawing.Size(145, 23);
            this.lblEvenCount.TabIndex = 0;
            this.lblEvenCount.Text = "Четных чисел: 0";
            // 
            // lblOddCount
            // 
            this.lblOddCount.AutoSize = true;
            this.lblOddCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOddCount.ForeColor = System.Drawing.Color.Red;
            this.lblOddCount.Location = new System.Drawing.Point(11, 53);
            this.lblOddCount.Name = "lblOddCount";
            this.lblOddCount.Size = new System.Drawing.Size(165, 23);
            this.lblOddCount.TabIndex = 1;
            this.lblOddCount.Text = "Нечетных чисел: 0";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(229, 64);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 32);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(549, 298);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 32);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormTask3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 364);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.groupBoxCount);
            this.Controls.Add(this.flowLayoutPanel);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTask3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача 3: Подсчет четных и нечетных";
            this.groupBoxCount.ResumeLayout(false);
            this.groupBoxCount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}