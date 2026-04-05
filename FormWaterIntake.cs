using System.Reflection.Emit;
using SuperCalculator.Enums;

namespace SuperCalculator
{
    public partial class FormWaterIntake : Form
    {
        Gender selectedGender;
        ActivityLevel activityLevel;
        Unit selectedUnit;
        string name;
        int age;
        int height;
        int weight;

        public FormWaterIntake()
        {
            InitializeComponent();
            activityLevelComboBox.DataSource = Enum.GetValues(typeof(ActivityLevel));
            activityLevelComboBox.SelectedItem = ActivityLevel.Low;

            genderFemaleRadioBtn.Tag = Gender.Female;
            genderFemaleRadioBtn.Text = Gender.Female.ToString();

            genderMaleRadionBtn.Tag = Gender.Male;
            genderMaleRadionBtn.Text = Gender.Male.ToString();

        }

        private void nameInput_TextChanged(object sender, EventArgs e)
        {
            TextBox nameInputTextBox = (TextBox)sender;
            name = nameInputTextBox.Text;
        }

        private void radioGender_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton genderRadioBtn = (RadioButton)sender;

            if (genderRadioBtn.Checked)
            {
                selectedGender = (Gender)genderRadioBtn.Tag;
            }
        }

        private void comboActivity_SelectedIndexChanged(object sender, EventArgs e)
        {
            activityLevel = (ActivityLevel)activityLevelComboBox.SelectedItem;
        }

        private void weightInput_TextChanged(object sender, EventArgs e)
        {
            // Read value from selectedUnit
            // if imperial weightInLbs * 0,453592
            // else no conversion
        }

        private void heightInput_TextChanged(object sender, EventArgs e)
        {
            // Read value from selectedUnit
            // if imperial height * 12.0 + inches = all in inches
            // height *= 2.54 - inches to cm
        }

        private void yearInput_TextChanged(object sender, EventArgs e)
        {
            TextBox yearInputTextBox = (TextBox)sender;

            if (int.TryParse(yearInputTextBox.Text, out int value))
            {
                int birthYear = value;
                age = DateTime.Now.Year - birthYear;
            }

        }

        private void radioMetrics_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (!rb.Checked) return;

            if (rb == metricRadtioBtn)
            {
                heightTextBox.Enabled = true;
                weightTextBox.Enabled = true;
                inchesTextBox.Visible = false;

                heightLabel.Text = "Height (cm)";
                weightLabel.Text = "Weight (kg)";

                selectedUnit = Unit.Metric;
            }
            else if (rb == imperialRadioBtn)
            {
                heightTextBox.Enabled = true;
                weightTextBox.Enabled = true;
                inchesTextBox.Visible = true;

                heightLabel.Text = "Height (ft and in)";
                weightLabel.Text = "Weight (lb)";

                selectedUnit = Unit.Imperial;
            }
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            // Enable button when values are set: name, selectedGender, activityLevel, year, selectedUnit

            // Calculate base water intake - create a method that returns the appropriate multiplier for each factor
            // baseIntake = 33 ml / kg of body weight

            //Adjust per gender
            // Male increate by 10%
            // Female decrease intake by 10%

            // Adjust by age
            // Increase by 10% for people under 30
            // Decrease by 10% for adults over 55
            // No adjustment between 30 and 55

            // Adjust by height
            // increase intake by 5% if taller than 175cm
            // decrease by 5% if shorter than 160cm
            // no adjustment between 160 and 175 cm

            //Adjust by acitivy level
            // Low  - no adjustment
            // Medium increase by 20%
            // High + increase by 50%


            //switch (level)
            //{
            //    case "Low":
            //        multiplier = 1.0;
            //        break;
            //    case "Medium":
            //        multiplier = 1.2;
            //        break;
            //    case "High":
            //        multiplier = 1.5;
            //        break;
            //}
        }
    }
}
