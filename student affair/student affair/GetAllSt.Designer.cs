namespace student_affair
{
    partial class GetAllSt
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
            alldata = new DataGridView();
            Goback = new Button();
            ((System.ComponentModel.ISupportInitialize)alldata).BeginInit();
            SuspendLayout();
            // 
            // alldata
            // 
            alldata.AllowUserToOrderColumns = true;
            alldata.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            alldata.Location = new Point(12, 28);
            alldata.Name = "alldata";
            alldata.RowHeadersWidth = 51;
            alldata.Size = new Size(576, 366);
            alldata.TabIndex = 0;
            // 
            // Goback
            // 
            Goback.BackColor = Color.FromArgb(255, 192, 255);
            Goback.Location = new Point(12, 400);
            Goback.Name = "Goback";
            Goback.Size = new Size(129, 29);
            Goback.TabIndex = 1;
            Goback.Text = "Create student";
            Goback.UseVisualStyleBackColor = false;
            Goback.Click += Goback_Click;
            // 
            // GetAllSt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 0, 192);
            ClientSize = new Size(600, 442);
            Controls.Add(Goback);
            Controls.Add(alldata);
            Name = "GetAllSt";
            Text = "Get All Students";
            ((System.ComponentModel.ISupportInitialize)alldata).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView alldata;
        private Button Goback;
    }
}