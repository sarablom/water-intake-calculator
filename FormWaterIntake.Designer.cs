namespace SuperCalculator
{
    partial class FormWaterIntake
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
            components = new System.ComponentModel.Container();
            dailtyWaterGroupWrapper = new GroupBox();
            recommendationsGroupBox = new GroupBox();
            dailyWaterIntakeLabel = new Label();
            outPutTextBox = new TextBox();
            outPutTextBox2 = new TextBox();
            unitGroupBox = new GroupBox();
            imperialRadioBtn = new RadioButton();
            metricRadtioBtn = new RadioButton();
            calculateBtn = new Button();
            personalInfoGroup = new GroupBox();
            inchesTextBox = new TextBox();
            weightTextBox = new TextBox();
            heightTextBox = new TextBox();
            nameTextBox = new TextBox();
            otherDataGroup = new GroupBox();
            yearInput = new TextBox();
            activityLevelComboBox = new ComboBox();
            birthYearLabel = new Label();
            activityLevelLabel = new Label();
            genderGroup = new GroupBox();
            genderMaleRadionBtn = new RadioButton();
            genderFemaleRadioBtn = new RadioButton();
            weightLabel = new Label();
            heightLabel = new Label();
            nameLabel = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            dailtyWaterGroupWrapper.SuspendLayout();
            recommendationsGroupBox.SuspendLayout();
            unitGroupBox.SuspendLayout();
            personalInfoGroup.SuspendLayout();
            otherDataGroup.SuspendLayout();
            genderGroup.SuspendLayout();
            SuspendLayout();
            // 
            // dailtyWaterGroupWrapper
            // 
            dailtyWaterGroupWrapper.Controls.Add(recommendationsGroupBox);
            dailtyWaterGroupWrapper.Controls.Add(unitGroupBox);
            dailtyWaterGroupWrapper.Controls.Add(calculateBtn);
            dailtyWaterGroupWrapper.Controls.Add(personalInfoGroup);
            dailtyWaterGroupWrapper.Location = new Point(31, 26);
            dailtyWaterGroupWrapper.Name = "dailtyWaterGroupWrapper";
            dailtyWaterGroupWrapper.Size = new Size(725, 376);
            dailtyWaterGroupWrapper.TabIndex = 0;
            dailtyWaterGroupWrapper.TabStop = false;
            dailtyWaterGroupWrapper.Text = "Daily water intake";
            // 
            // recommendationsGroupBox
            // 
            recommendationsGroupBox.Controls.Add(dailyWaterIntakeLabel);
            recommendationsGroupBox.Controls.Add(outPutTextBox);
            recommendationsGroupBox.Controls.Add(outPutTextBox2);
            recommendationsGroupBox.Location = new Point(24, 248);
            recommendationsGroupBox.Name = "recommendationsGroupBox";
            recommendationsGroupBox.Size = new Size(680, 100);
            recommendationsGroupBox.TabIndex = 3;
            recommendationsGroupBox.TabStop = false;
            recommendationsGroupBox.Text = "Recommended daily intake for";
            // 
            // dailyWaterIntakeLabel
            // 
            dailyWaterIntakeLabel.AutoSize = true;
            dailyWaterIntakeLabel.Location = new Point(15, 36);
            dailyWaterIntakeLabel.Name = "dailyWaterIntakeLabel";
            dailyWaterIntakeLabel.Size = new Size(100, 15);
            dailyWaterIntakeLabel.TabIndex = 2;
            dailyWaterIntakeLabel.Text = "Daily water intake";
            // 
            // outPutTextBox
            // 
            outPutTextBox.Location = new Point(153, 33);
            outPutTextBox.Name = "outPutTextBox";
            outPutTextBox.ReadOnly = true;
            outPutTextBox.Size = new Size(242, 23);
            outPutTextBox.TabIndex = 1;
            // 
            // outPutTextBox2
            // 
            outPutTextBox2.Location = new Point(411, 33);
            outPutTextBox2.Name = "outPutTextBox2";
            outPutTextBox2.ReadOnly = true;
            outPutTextBox2.Size = new Size(242, 23);
            outPutTextBox2.TabIndex = 0;
            // 
            // unitGroupBox
            // 
            unitGroupBox.Controls.Add(imperialRadioBtn);
            unitGroupBox.Controls.Add(metricRadtioBtn);
            unitGroupBox.Location = new Point(325, 175);
            unitGroupBox.Name = "unitGroupBox";
            unitGroupBox.Size = new Size(379, 60);
            unitGroupBox.TabIndex = 2;
            unitGroupBox.TabStop = false;
            unitGroupBox.Text = "Unit";
            // 
            // imperialRadioBtn
            // 
            imperialRadioBtn.AutoSize = true;
            imperialRadioBtn.Location = new Point(156, 24);
            imperialRadioBtn.Name = "imperialRadioBtn";
            imperialRadioBtn.Size = new Size(105, 19);
            imperialRadioBtn.TabIndex = 1;
            imperialRadioBtn.TabStop = true;
            imperialRadioBtn.Text = "Imperial (ft lbs)";
            imperialRadioBtn.UseVisualStyleBackColor = true;
            imperialRadioBtn.CheckedChanged += radioMetrics_CheckedChanged;
            // 
            // metricRadtioBtn
            // 
            metricRadtioBtn.AutoSize = true;
            metricRadtioBtn.Location = new Point(27, 24);
            metricRadtioBtn.Name = "metricRadtioBtn";
            metricRadtioBtn.Size = new Size(106, 19);
            metricRadtioBtn.TabIndex = 0;
            metricRadtioBtn.Text = "Metric (kg, cm)";
            metricRadtioBtn.UseVisualStyleBackColor = true;
            metricRadtioBtn.CheckedChanged += radioMetrics_CheckedChanged;
            // 
            // calculateBtn
            // 
            calculateBtn.BackColor = SystemColors.HotTrack;
            calculateBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculateBtn.ForeColor = SystemColors.ControlLightLight;
            calculateBtn.Location = new Point(58, 186);
            calculateBtn.Name = "calculateBtn";
            calculateBtn.Size = new Size(198, 42);
            calculateBtn.TabIndex = 1;
            calculateBtn.Text = "Calculate";
            calculateBtn.UseVisualStyleBackColor = false;
            calculateBtn.Click += calculateBtn_Click;
            // 
            // personalInfoGroup
            // 
            personalInfoGroup.Controls.Add(inchesTextBox);
            personalInfoGroup.Controls.Add(weightTextBox);
            personalInfoGroup.Controls.Add(heightTextBox);
            personalInfoGroup.Controls.Add(nameTextBox);
            personalInfoGroup.Controls.Add(otherDataGroup);
            personalInfoGroup.Controls.Add(genderGroup);
            personalInfoGroup.Controls.Add(weightLabel);
            personalInfoGroup.Controls.Add(heightLabel);
            personalInfoGroup.Controls.Add(nameLabel);
            personalInfoGroup.Location = new Point(24, 38);
            personalInfoGroup.Name = "personalInfoGroup";
            personalInfoGroup.Size = new Size(680, 125);
            personalInfoGroup.TabIndex = 0;
            personalInfoGroup.TabStop = false;
            personalInfoGroup.Text = "Personal info";
            // 
            // inchesTextBox
            // 
            inchesTextBox.Location = new Point(219, 52);
            inchesTextBox.Name = "inchesTextBox";
            inchesTextBox.Size = new Size(81, 23);
            inchesTextBox.TabIndex = 13;
            inchesTextBox.Visible = false;
            inchesTextBox.TextChanged += heightInput_TextChanged;
            // 
            // weightTextBox
            // 
            weightTextBox.Enabled = false;
            weightTextBox.Location = new Point(122, 82);
            weightTextBox.Name = "weightTextBox";
            weightTextBox.Size = new Size(81, 23);
            weightTextBox.TabIndex = 12;
            weightTextBox.TextChanged += weightInput_TextChanged;
            // 
            // heightTextBox
            // 
            heightTextBox.Enabled = false;
            heightTextBox.Location = new Point(122, 52);
            heightTextBox.Name = "heightTextBox";
            heightTextBox.Size = new Size(81, 23);
            heightTextBox.TabIndex = 11;
            heightTextBox.TextChanged += heightInput_TextChanged;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(122, 22);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(178, 23);
            nameTextBox.TabIndex = 10;
            nameTextBox.TextChanged += nameInput_TextChanged;
            // 
            // otherDataGroup
            // 
            otherDataGroup.Controls.Add(yearInput);
            otherDataGroup.Controls.Add(activityLevelComboBox);
            otherDataGroup.Controls.Add(birthYearLabel);
            otherDataGroup.Controls.Add(activityLevelLabel);
            otherDataGroup.Location = new Point(441, 19);
            otherDataGroup.Name = "otherDataGroup";
            otherDataGroup.Size = new Size(225, 87);
            otherDataGroup.TabIndex = 9;
            otherDataGroup.TabStop = false;
            otherDataGroup.Text = "Other Data";
            // 
            // yearInput
            // 
            yearInput.Location = new Point(116, 48);
            yearInput.Name = "yearInput";
            yearInput.Size = new Size(94, 23);
            yearInput.TabIndex = 13;
            yearInput.TextChanged += yearInput_TextChanged;
            // 
            // activityLevelComboBox
            // 
            activityLevelComboBox.FormattingEnabled = true;
            activityLevelComboBox.Location = new Point(116, 19);
            activityLevelComboBox.Name = "activityLevelComboBox";
            activityLevelComboBox.Size = new Size(94, 23);
            activityLevelComboBox.TabIndex = 3;
            activityLevelComboBox.SelectedIndexChanged += comboActivity_SelectedIndexChanged;
            // 
            // birthYearLabel
            // 
            birthYearLabel.AutoSize = true;
            birthYearLabel.Location = new Point(6, 49);
            birthYearLabel.Name = "birthYearLabel";
            birthYearLabel.Size = new Size(104, 15);
            birthYearLabel.TabIndex = 2;
            birthYearLabel.Text = "Birth Year (NNNN)";
            // 
            // activityLevelLabel
            // 
            activityLevelLabel.AutoSize = true;
            activityLevelLabel.Location = new Point(6, 24);
            activityLevelLabel.Name = "activityLevelLabel";
            activityLevelLabel.Size = new Size(77, 15);
            activityLevelLabel.TabIndex = 1;
            activityLevelLabel.Text = "Activity Level";
            // 
            // genderGroup
            // 
            genderGroup.Controls.Add(genderMaleRadionBtn);
            genderGroup.Controls.Add(genderFemaleRadioBtn);
            genderGroup.Location = new Point(329, 19);
            genderGroup.Name = "genderGroup";
            genderGroup.Size = new Size(84, 87);
            genderGroup.TabIndex = 8;
            genderGroup.TabStop = false;
            genderGroup.Text = "Gender";
            // 
            // genderMaleRadionBtn
            // 
            genderMaleRadionBtn.AutoSize = true;
            genderMaleRadionBtn.Location = new Point(6, 47);
            genderMaleRadionBtn.Name = "genderMaleRadionBtn";
            genderMaleRadionBtn.Size = new Size(14, 13);
            genderMaleRadionBtn.TabIndex = 1;
            genderMaleRadionBtn.TabStop = true;
            genderMaleRadionBtn.UseVisualStyleBackColor = true;
            genderMaleRadionBtn.CheckedChanged += radioGender_CheckedChanged;
            // 
            // genderFemaleRadioBtn
            // 
            genderFemaleRadioBtn.AutoSize = true;
            genderFemaleRadioBtn.Checked = true;
            genderFemaleRadioBtn.Location = new Point(6, 22);
            genderFemaleRadioBtn.Name = "genderFemaleRadioBtn";
            genderFemaleRadioBtn.Size = new Size(14, 13);
            genderFemaleRadioBtn.TabIndex = 0;
            genderFemaleRadioBtn.TabStop = true;
            genderFemaleRadioBtn.UseVisualStyleBackColor = true;
            genderFemaleRadioBtn.CheckedChanged += radioGender_CheckedChanged;
            // 
            // weightLabel
            // 
            weightLabel.AutoSize = true;
            weightLabel.Location = new Point(14, 86);
            weightLabel.Name = "weightLabel";
            weightLabel.Size = new Size(45, 15);
            weightLabel.TabIndex = 5;
            weightLabel.Text = "Weight";
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Location = new Point(14, 57);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new Size(43, 15);
            heightLabel.TabIndex = 3;
            heightLabel.Text = "Height";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(14, 28);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(39, 15);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // FormWaterIntake
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dailtyWaterGroupWrapper);
            Name = "FormWaterIntake";
            Text = "Water Intake Calculator";
            dailtyWaterGroupWrapper.ResumeLayout(false);
            recommendationsGroupBox.ResumeLayout(false);
            recommendationsGroupBox.PerformLayout();
            unitGroupBox.ResumeLayout(false);
            unitGroupBox.PerformLayout();
            personalInfoGroup.ResumeLayout(false);
            personalInfoGroup.PerformLayout();
            otherDataGroup.ResumeLayout(false);
            otherDataGroup.PerformLayout();
            genderGroup.ResumeLayout(false);
            genderGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox dailtyWaterGroupWrapper;
        private GroupBox personalInfoGroup;
        private Label nameLabel;
        private Label heightLabel;
        private Label weightLabel;
        private GroupBox genderGroup;
        private RadioButton genderFemaleRadioBtn;
        private GroupBox otherDataGroup;
        private RadioButton genderMaleRadionBtn;
        private Label activityLevelLabel;
        private Label birthYearLabel;
        private ComboBox activityLevelComboBox;
        private GroupBox unitGroupBox;
        private RadioButton metricRadtioBtn;
        private Button calculateBtn;
        private RadioButton imperialRadioBtn;
        private GroupBox recommendationsGroupBox;
        private TextBox outPutTextBox2;
        private ContextMenuStrip contextMenuStrip1;
        private Label dailyWaterIntakeLabel;
        private TextBox outPutTextBox;
        private TextBox weightTextBox;
        private TextBox heightTextBox;
        private TextBox nameTextBox;
        private TextBox inchesTextBox;
        private TextBox yearInput;
    }
}
