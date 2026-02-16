namespace AppointmentNote
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            AppointmentID = new TextBox();
            dataGridView1 = new DataGridView();
            Subject = new TextBox();
            Importance = new ComboBox();
            Status = new ComboBox();
            AddBut = new Button();
            ClearBut = new Button();
            ExitBut = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 15);
            label1.Name = "label1";
            label1.Size = new Size(200, 37);
            label1.TabIndex = 0;
            label1.Text = "AppointmentID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(122, 80);
            label2.Name = "label2";
            label2.Size = new Size(104, 37);
            label2.TabIndex = 1;
            label2.Text = "Subject";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(74, 140);
            label3.Name = "label3";
            label3.Size = new Size(152, 37);
            label3.TabIndex = 2;
            label3.Text = "Importance";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(137, 206);
            label4.Name = "label4";
            label4.Size = new Size(89, 37);
            label4.TabIndex = 3;
            label4.Text = "Status";
            // 
            // AppointmentID
            // 
            AppointmentID.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AppointmentID.Location = new Point(232, 12);
            AppointmentID.Name = "AppointmentID";
            AppointmentID.Size = new Size(211, 43);
            AppointmentID.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 276);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(760, 246);
            dataGridView1.TabIndex = 5;
            // 
            // Subject
            // 
            Subject.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Subject.Location = new Point(232, 74);
            Subject.Name = "Subject";
            Subject.Size = new Size(211, 43);
            Subject.TabIndex = 6;
            // 
            // Importance
            // 
            Importance.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Importance.FormattingEnabled = true;
            Importance.Location = new Point(232, 137);
            Importance.Name = "Importance";
            Importance.Size = new Size(211, 45);
            Importance.TabIndex = 7;
            // 
            // Status
            // 
            Status.Font = new Font("Leelawadee UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Status.FormattingEnabled = true;
            Status.Location = new Point(232, 203);
            Status.Name = "Status";
            Status.Size = new Size(211, 45);
            Status.TabIndex = 8;
            // 
            // AddBut
            // 
            AddBut.Font = new Font("Leelawadee UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddBut.Location = new Point(527, 17);
            AddBut.Name = "AddBut";
            AddBut.Size = new Size(166, 39);
            AddBut.TabIndex = 9;
            AddBut.Text = "Add";
            AddBut.UseVisualStyleBackColor = true;
            AddBut.Click += AddBut_Click;
            // 
            // ClearBut
            // 
            ClearBut.Font = new Font("Leelawadee UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClearBut.Location = new Point(527, 82);
            ClearBut.Name = "ClearBut";
            ClearBut.Size = new Size(166, 39);
            ClearBut.TabIndex = 10;
            ClearBut.Text = "Clear";
            ClearBut.UseVisualStyleBackColor = true;
            // 
            // ExitBut
            // 
            ExitBut.Font = new Font("Leelawadee UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExitBut.Location = new Point(527, 156);
            ExitBut.Name = "ExitBut";
            ExitBut.Size = new Size(166, 39);
            ExitBut.TabIndex = 11;
            ExitBut.Text = "Exit";
            ExitBut.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(ExitBut);
            Controls.Add(ClearBut);
            Controls.Add(AddBut);
            Controls.Add(Status);
            Controls.Add(Importance);
            Controls.Add(Subject);
            Controls.Add(dataGridView1);
            Controls.Add(AppointmentID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "โปรแกรมบันทึกการนัดหมาย";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox AppointmentID;
        private DataGridView dataGridView1;
        private TextBox Subject;
        private ComboBox Importance;
        private ComboBox Status;
        private Button AddBut;
        private Button ClearBut;
        private Button ExitBut;
    }
}
