namespace Zadanue_2
{
    partial class FormTask2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
        private System.Windows.Forms.Label lblArraySize;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.Label lblMinResult;
        private System.Windows.Forms.Label lblMaxResult;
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
            this.lblSize = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblArraySize = new System.Windows.Forms.Label();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.lblMinResult = new System.Windows.Forms.Label();
            this.lblMaxResult = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxResults.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(340, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Задача 2: Поиск максимума и минимума";

            // lblSize
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(20, 60);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(105, 15);
            this.lblSize.TabIndex = 1;
            this.lblSize.Text = "Размер массива N:";

            // txtSize
            this.txtSize.Location = new System.Drawing.Point(130, 57);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(60, 23);
            this.txtSize.TabIndex = 2;
            this.txtSize.Text = "10";
            this.txtSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSize.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSize_KeyPress);

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(210, 55);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(120, 30);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Сгенерировать";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // flowLayoutPanel
            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel.Location = new System.Drawing.Point(20, 100);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(460, 120);
            this.flowLayoutPanel.TabIndex = 4;

            // lblArraySize
            this.lblArraySize.AutoSize = true;
            this.lblArraySize.Location = new System.Drawing.Point(20, 230);
            this.lblArraySize.Name = "lblArraySize";
            this.lblArraySize.Size = new System.Drawing.Size(95, 15);
            this.lblArraySize.TabIndex = 5;
            this.lblArraySize.Text = "Размер массива:";

            // groupBoxResults
            this.groupBoxResults.Controls.Add(this.lblMinResult);
            this.groupBoxResults.Controls.Add(this.lblMaxResult);
            this.groupBoxResults.Location = new System.Drawing.Point(20, 260);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(460, 80);
            this.groupBoxResults.TabIndex = 6;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результаты поиска";

            // lblMinResult
            this.lblMinResult.AutoSize = true;
            this.lblMinResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMinResult.ForeColor = System.Drawing.Color.Green;
            this.lblMinResult.Location = new System.Drawing.Point(10, 25);
            this.lblMinResult.Name = "lblMinResult";
            this.lblMinResult.Size = new System.Drawing.Size(124, 15);
            this.lblMinResult.TabIndex = 0;
            this.lblMinResult.Text = "Минимальный элемент:";

            // lblMaxResult
            this.lblMaxResult.AutoSize = true;
            this.lblMaxResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMaxResult.ForeColor = System.Drawing.Color.Red;
            this.lblMaxResult.Location = new System.Drawing.Point(10, 50);
            this.lblMaxResult.Name = "lblMaxResult";
            this.lblMaxResult.Size = new System.Drawing.Size(129, 15);
            this.lblMaxResult.TabIndex = 1;
            this.lblMaxResult.Text = "Максимальный элемент:";

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(130, 360);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(270, 360);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // FormTask2
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 411);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.lblArraySize);
            this.Controls.Add(this.flowLayoutPanel);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTask2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача 2: Поиск максимума и минимума";
            this.groupBoxResults.ResumeLayout(false);
            this.groupBoxResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}