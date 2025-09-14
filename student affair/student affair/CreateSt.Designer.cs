
namespace student_affair
{
    partial class student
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
            Save = new Button();
            StudentName = new TextBox();
            SName = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            StudentMobil = new TextBox();
            StudentAge = new TextBox();
            Cancel = new Button();
            Result = new Label();
            Error = new Label();
            getall = new Button();
            getbyid = new Button();
            SuspendLayout();
            // 
            // Save
            // 
            Save.BackColor = Color.FromArgb(255, 192, 255);
            Save.Location = new Point(146, 259);
            Save.Name = "Save";
            Save.Size = new Size(94, 29);
            Save.TabIndex = 0;
            Save.Text = "save";
            Save.UseVisualStyleBackColor = false;
            Save.Click += Save_Click;
            // 
            // StudentName
            // 
            StudentName.Location = new Point(124, 45);
            StudentName.Name = "StudentName";
            StudentName.Size = new Size(322, 27);
            StudentName.TabIndex = 1;
            // 
            // SName
            // 
            SName.AutoSize = true;
            SName.ForeColor = Color.FromArgb(64, 0, 64);
            SName.Location = new Point(48, 52);
            SName.Name = "SName";
            SName.Size = new Size(49, 20);
            SName.TabIndex = 2;
            SName.Text = "Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(64, 0, 64);
            label1.Location = new Point(47, 159);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 3;
            label1.Text = "Mobil";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(64, 0, 64);
            label2.Location = new Point(48, 110);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 4;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(64, 0, 64);
            label3.Location = new Point(48, 82);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 5;
            // 
            // StudentMobil
            // 
            StudentMobil.Location = new Point(124, 156);
            StudentMobil.Name = "StudentMobil";
            StudentMobil.Size = new Size(322, 27);
            StudentMobil.TabIndex = 6;
            // 
            // StudentAge
            // 
            StudentAge.Location = new Point(125, 103);
            StudentAge.Name = "StudentAge";
            StudentAge.Size = new Size(322, 27);
            StudentAge.TabIndex = 7;
            // 
            // Cancel
            // 
            Cancel.BackColor = Color.FromArgb(255, 192, 255);
            Cancel.Location = new Point(329, 259);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(94, 29);
            Cancel.TabIndex = 8;
            Cancel.Text = "cancel";
            Cancel.UseVisualStyleBackColor = false;
            Cancel.Click += Cancel_Click;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(124, 198);
            Result.Name = "Result";
            Result.Size = new Size(9, 20);
            Result.TabIndex = 9;
            Result.Text = "\r\n";
            // 
            // Error
            // 
            Error.AutoSize = true;
            Error.Location = new Point(124, 228);
            Error.Name = "Error";
            Error.Size = new Size(0, 20);
            Error.TabIndex = 10;
            // 
            // getall
            // 
            getall.BackColor = Color.FromArgb(255, 192, 255);
            getall.Location = new Point(87, 294);
            getall.Name = "getall";
            getall.Size = new Size(153, 29);
            getall.TabIndex = 11;
            getall.Text = "show all students";
            getall.UseVisualStyleBackColor = false;
            getall.Click += button1_Click;
            // 
            // getbyid
            // 
            getbyid.BackColor = Color.FromArgb(255, 192, 255);
            getbyid.Location = new Point(329, 294);
            getbyid.Name = "getbyid";
            getbyid.Size = new Size(167, 29);
            getbyid.TabIndex = 12;
            getbyid.Text = "get student by id";
            getbyid.UseVisualStyleBackColor = false;
            getbyid.Click += getbyid_Click;
            // 
            // student
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(192, 0, 192);
            ClientSize = new Size(598, 355);
            Controls.Add(getbyid);
            Controls.Add(getall);
            Controls.Add(Error);
            Controls.Add(Result);
            Controls.Add(Cancel);
            Controls.Add(StudentAge);
            Controls.Add(StudentMobil);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(SName);
            Controls.Add(StudentName);
            Controls.Add(Save);
            Name = "student";
            Text = "Create student";
            ResumeLayout(false);
            PerformLayout();
        }

        private void student_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button Save;
        private TextBox StudentName;
        private Label SName;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox StudentMobil;
        private TextBox StudentAge;
        private Button Cancel;
        private Label Result;
        private Label Error;
        private Button getall;
        private Button getbyid;
    }
}
