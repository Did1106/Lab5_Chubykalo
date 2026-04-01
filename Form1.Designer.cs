namespace Lab5_Chubykalo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtInputTask1 = new System.Windows.Forms.RichTextBox();
            this.btnTask1 = new System.Windows.Forms.Button();
            this.lblResultTask1 = new System.Windows.Forms.Label();

            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtInputTask2 = new System.Windows.Forms.TextBox();
            this.btnTask2 = new System.Windows.Forms.Button();
            this.txtOutputTask2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();

            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // groupBox1 (Завдання 1)
            this.groupBox1.Controls.Add(this.txtInputTask1);
            this.groupBox1.Controls.Add(this.btnTask1);
            this.groupBox1.Controls.Add(this.lblResultTask1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(360, 300);
            this.groupBox1.Text = "Завдання 1: Відсоток слів на літеру 'а'";

            this.txtInputTask1.Location = new System.Drawing.Point(15, 30);
            this.txtInputTask1.Size = new System.Drawing.Size(330, 150);
            this.txtInputTask1.Text = "Акула плавала в океані. Вона шукала апетитну рибу, але знайшла лише ананас.";

            this.btnTask1.Location = new System.Drawing.Point(15, 190);
            this.btnTask1.Size = new System.Drawing.Size(330, 40);
            this.btnTask1.Text = "Обчислити відсоток";
            this.btnTask1.Click += new System.EventHandler(this.btnTask1_Click);

            this.lblResultTask1.Location = new System.Drawing.Point(15, 240);
            this.lblResultTask1.Size = new System.Drawing.Size(330, 40);
            this.lblResultTask1.Text = "Результат: ";
            this.lblResultTask1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // groupBox2 (Завдання 2)
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtInputTask2);
            this.groupBox2.Controls.Add(this.btnTask2);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtOutputTask2);
            this.groupBox2.Location = new System.Drawing.Point(390, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(380, 300);
            this.groupBox2.Text = "Завдання 2: Видалення не-літер";

            this.label1.Location = new System.Drawing.Point(15, 30);
            this.label1.Size = new System.Drawing.Size(350, 20);
            this.label1.Text = "Початковий рядок (з цифрами та символами):";

            this.txtInputTask2.Location = new System.Drawing.Point(15, 55);
            this.txtInputTask2.Size = new System.Drawing.Size(350, 23);
            this.txtInputTask2.Text = "C# - це круто! 100% задоволення від коду 2026 року.";

            this.btnTask2.Location = new System.Drawing.Point(15, 100);
            this.btnTask2.Size = new System.Drawing.Size(350, 40);
            this.btnTask2.Text = "Залишити тільки літери";
            this.btnTask2.Click += new System.EventHandler(this.btnTask2_Click);

            this.label2.Location = new System.Drawing.Point(15, 160);
            this.label2.Size = new System.Drawing.Size(350, 20);
            this.label2.Text = "Очищений рядок:";

            this.txtOutputTask2.Location = new System.Drawing.Point(15, 185);
            this.txtOutputTask2.Size = new System.Drawing.Size(350, 23);
            this.txtOutputTask2.ReadOnly = true; // Забороняємо ввід, це поле лише для виводу

            // Form1
            this.ClientSize = new System.Drawing.Size(784, 331);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Text = "Лабораторна 5 - Рядки (Варіант 5)";

            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox txtInputTask1;
        private System.Windows.Forms.Button btnTask1;
        private System.Windows.Forms.Label lblResultTask1;

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtInputTask2;
        private System.Windows.Forms.Button btnTask2;
        private System.Windows.Forms.TextBox txtOutputTask2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}