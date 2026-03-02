namespace Zadanue_2
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.Button btnOpenTask;
        private System.Windows.Forms.Button btnExit;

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
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.btnOpenTask = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // listBoxTasks
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.ItemHeight = 15;
            this.listBoxTasks.Location = new System.Drawing.Point(20, 20);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(340, 154);
            this.listBoxTasks.TabIndex = 0;

            // btnOpenTask
            this.btnOpenTask.Location = new System.Drawing.Point(20, 190);
            this.btnOpenTask.Name = "btnOpenTask";
            this.btnOpenTask.Size = new System.Drawing.Size(120, 30);
            this.btnOpenTask.TabIndex = 1;
            this.btnOpenTask.Text = "Открыть задачу";
            this.btnOpenTask.UseVisualStyleBackColor = true;
            this.btnOpenTask.Click += new System.EventHandler(this.btnOpenTask_Click);

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(240, 190);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(120, 30);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 241);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnOpenTask);
            this.Controls.Add(this.listBoxTasks);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа: Массивы";
            this.ResumeLayout(false);
        }
    }
}