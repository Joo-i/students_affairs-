namespace student_affair
{
    partial class GetById
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            id = new TextBox();
            search = new Button();
            label2 = new Label();
            goback = new Button();
            ubdate = new Button();
            delete = new Button();
            save = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 192, 255);
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "enter the student ID: ";
            // 
            // id
            // 
            id.Location = new Point(179, 23);
            id.Name = "id";
            id.Size = new Size(125, 27);
            id.TabIndex = 1;
            // 
            // search
            // 
            search.BackColor = Color.FromArgb(255, 192, 255);
            search.Location = new Point(344, 22);
            search.Name = "search";
            search.Size = new Size(119, 29);
            search.TabIndex = 2;
            search.Text = "search";
            search.UseVisualStyleBackColor = false;
            search.Click += search_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 106);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 3;
            // 
            // goback
            // 
            goback.BackColor = Color.FromArgb(255, 192, 255);
            goback.Location = new Point(469, 22);
            goback.Name = "goback";
            goback.Size = new Size(116, 29);
            goback.TabIndex = 4;
            goback.Text = "create student";
            goback.UseVisualStyleBackColor = false;
            goback.Click += goback_Click;
            // 
            // ubdate
            // 
            ubdate.BackColor = Color.FromArgb(255, 192, 255);
            ubdate.Location = new Point(344, 65);
            ubdate.Name = "ubdate";
            ubdate.Size = new Size(117, 29);
            ubdate.TabIndex = 5;
            ubdate.Text = "ubdate student";
            ubdate.UseVisualStyleBackColor = false;
            ubdate.Visible = false;
            ubdate.Click += ubdate_Click;
            // 
            // delete
            // 
            delete.BackColor = Color.FromArgb(255, 192, 255);
            delete.Location = new Point(469, 65);
            delete.Name = "delete";
            delete.Size = new Size(116, 29);
            delete.TabIndex = 6;
            delete.Text = "delete student";
            delete.UseVisualStyleBackColor = false;
            delete.Visible = false;
            delete.Click += delete_Click;
            // 
            // save
            // 
            save.BackColor = Color.FromArgb(255, 192, 255);
            save.Location = new Point(427, 269);
            save.Name = "save";
            save.Size = new Size(94, 29);
            save.TabIndex = 7;
            save.Text = "Save";
            save.UseVisualStyleBackColor = false;
            save.Visible = false;
            save.Click += save_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(349, 148);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 8;
            label3.Text = "Name";
            label3.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(351, 215);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 9;
            label4.Text = "Mobil";
            label4.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(351, 182);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 10;
            label5.Text = "Age";
            label5.Visible = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(460, 212);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 11;
            textBox1.Visible = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(460, 179);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 12;
            textBox2.Visible = false;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(460, 145);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 13;
            textBox3.Visible = false;
            // 
            // GetById
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 0, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(save);
            Controls.Add(delete);
            Controls.Add(ubdate);
            Controls.Add(goback);
            Controls.Add(label2);
            Controls.Add(search);
            Controls.Add(id);
            Controls.Add(label1);
            Name = "GetById";
            Text = "GetById";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox id;
        private Button search;
        private Label label2;
        private Button goback;
        private Button ubdate;
        private Button delete;
        private Button save;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
    }
}