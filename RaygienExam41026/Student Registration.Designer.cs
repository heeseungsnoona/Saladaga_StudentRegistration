namespace RaygienExam41026
{
    partial class Student_Registration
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            Savebtn = new Button();
            FirstName = new TextBox();
            LastName = new TextBox();
            MiddleInitial = new TextBox();
            Address = new TextBox();
            ImageBox = new Button();
            dateTimePicker1 = new DateTimePicker();
            Gender = new ComboBox();
            Course = new ComboBox();
            Year = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(211, 19);
            label1.Name = "label1";
            label1.Size = new Size(445, 41);
            label1.TabIndex = 0;
            label1.Text = "STUDENT REGISTRATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(37, 87);
            label2.Name = "label2";
            label2.Size = new Size(89, 21);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(37, 120);
            label3.Name = "label3";
            label3.Size = new Size(87, 21);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(37, 152);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 3;
            label4.Text = "Middle Initial:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(37, 185);
            label5.Name = "label5";
            label5.Size = new Size(76, 21);
            label5.TabIndex = 4;
            label5.Text = "Birthdate:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(37, 214);
            label6.Name = "label6";
            label6.Size = new Size(64, 21);
            label6.TabIndex = 5;
            label6.Text = "Gender:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(36, 245);
            label7.Name = "label7";
            label7.Size = new Size(69, 21);
            label7.TabIndex = 6;
            label7.Text = "Address:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(35, 271);
            label8.Name = "label8";
            label8.Size = new Size(62, 21);
            label8.TabIndex = 7;
            label8.Text = "Course:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(37, 306);
            label9.Name = "label9";
            label9.Size = new Size(43, 21);
            label9.TabIndex = 8;
            label9.Text = "Year:";
            // 
            // Savebtn
            // 
            Savebtn.Font = new Font("Arial Narrow", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Savebtn.Location = new Point(657, 400);
            Savebtn.Name = "Savebtn";
            Savebtn.Size = new Size(131, 38);
            Savebtn.TabIndex = 10;
            Savebtn.Text = "SAVE";
            Savebtn.UseVisualStyleBackColor = true;
            Savebtn.Click += button1_Click;
            // 
            // FirstName
            // 
            FirstName.Location = new Point(143, 87);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(262, 23);
            FirstName.TabIndex = 11;
            FirstName.TextChanged += FirstName_TextChanged;
            // 
            // LastName
            // 
            LastName.Location = new Point(143, 121);
            LastName.Name = "LastName";
            LastName.Size = new Size(262, 23);
            LastName.TabIndex = 12;
            LastName.TextChanged += LastName_TextChanged;
            // 
            // MiddleInitial
            // 
            MiddleInitial.Location = new Point(143, 152);
            MiddleInitial.Name = "MiddleInitial";
            MiddleInitial.Size = new Size(262, 23);
            MiddleInitial.TabIndex = 13;
            // 
            // Address
            // 
            Address.Location = new Point(143, 245);
            Address.Name = "Address";
            Address.Size = new Size(262, 23);
            Address.TabIndex = 16;
            Address.TextChanged += Address_TextChanged;
            // 
            // ImageBox
            // 
            ImageBox.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ImageBox.Location = new Point(493, 86);
            ImageBox.Name = "ImageBox";
            ImageBox.Size = new Size(264, 240);
            ImageBox.TabIndex = 19;
            ImageBox.Text = "IMAGE";
            ImageBox.UseVisualStyleBackColor = true;
            ImageBox.Click += ImageBox_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(143, 183);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(263, 23);
            dateTimePicker1.TabIndex = 20;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // Gender
            // 
            Gender.FormattingEnabled = true;
            Gender.Items.AddRange(new object[] { "Female", "Male" });
            Gender.Location = new Point(143, 214);
            Gender.Name = "Gender";
            Gender.Size = new Size(262, 23);
            Gender.TabIndex = 21;
            Gender.SelectedIndexChanged += Gender_SelectedIndexChanged;
            // 
            // Course
            // 
            Course.FormattingEnabled = true;
            Course.Items.AddRange(new object[] { "BSIT", "BSME", "BTVTED", "TVET" });
            Course.Location = new Point(143, 274);
            Course.Name = "Course";
            Course.Size = new Size(262, 23);
            Course.TabIndex = 22;
            Course.SelectedIndexChanged += Course_SelectedIndexChanged;
            // 
            // Year
            // 
            Year.FormattingEnabled = true;
            Year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            Year.Location = new Point(143, 308);
            Year.Name = "Year";
            Year.Size = new Size(262, 23);
            Year.TabIndex = 23;
            Year.SelectedIndexChanged += Year_SelectedIndexChanged;
            // 
            // Student_Registration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Year);
            Controls.Add(Course);
            Controls.Add(Gender);
            Controls.Add(dateTimePicker1);
            Controls.Add(ImageBox);
            Controls.Add(Address);
            Controls.Add(MiddleInitial);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(Savebtn);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Cursor = Cursors.Hand;
            Name = "Student_Registration";
            Text = "Student_Registration";
            Load += Student_Registration_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button Savebtn;
        private TextBox FirstName;
        private TextBox LastName;
        private TextBox MiddleInitial;
        private TextBox Address;
        private Button ImageBox;
        private DateTimePicker dateTimePicker1;
        private ComboBox Gender;
        private ComboBox Course;
        private ComboBox Year;
    }
}