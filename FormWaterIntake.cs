using System.Reflection.Emit;
using SuperCalculator.Enums;

namespace SuperCalculator
{
    public partial class FormWaterIntake : Form
    {
        Person person = new Person();
        Unit selectedUnit;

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
            person.SetName(nameInputTextBox.Text);
        }

        private void radioGender_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton genderRadioBtn = (RadioButton)sender;

            if (genderRadioBtn.Checked)
            {
                person.SetGender((Gender)genderRadioBtn.Tag);
            }
        }

        private void comboActivity_SelectedIndexChanged(object sender, EventArgs e)
        {
            person.SetActivityLevel((ActivityLevel)activityLevelComboBox.SelectedItem);
        }

        private void weightInput_TextChanged(object sender, EventArgs e)
        {
            TextBox weightInputTextBox = (TextBox)sender;

            if (int.TryParse(weightInputTextBox.Text, out int value))
            {
                if (selectedUnit == Unit.Metric)
                {
                    person.SetWeight(value);
                }
                else
                {
                    double convertedWeightFromLbs = value * 0.453592;
                    person.SetWeight((int)Math.Round(convertedWeightFromLbs));
                }
            }
        }

        private void heightInput_TextChanged(object sender, EventArgs e)
        {
            TextBox heightInputTextBox = (TextBox)sender;
            TextBox inchesInputTextbox = (TextBox)sender;

            if (int.TryParse(heightInputTextBox.Text, out int value))
            {
                if (selectedUnit == Unit.Metric)
                {
                    person.SetHeight(value);
                }
                else
                {
                    int height = value;

                    if (int.TryParse(inchesInputTextbox.Text, out int inches))
                        height = height * 12 + inches;
                        person.SetHeight(height);
                }

            }

        }

        private void yearInput_TextChanged(object sender, EventArgs e)
        {
            TextBox yearInputTextBox = (TextBox)sender;

            if (int.TryParse(yearInputTextBox.Text, out int value))
            {
                int birthYear = value;
                int age = DateTime.Now.Year - birthYear;
                person.SetAge(age);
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
            recommendationsGroupBox.Text += " " + person.GetName();

            WaterIntakeCalculator calculator = new WaterIntakeCalculator(person);

            double result = calculator.Calculate();
            int glassVolume = 240;
            double numberOfGlasses = result / glassVolume;

            if (selectedUnit == Unit.Metric)
            {
                outPutTextBox.Text = $"{result:F1} ml per day";
            } else
            {
                double resultInOnuces = result * 0.033814;
                outPutTextBox.Text = $"{resultInOnuces:F1} ounces per day";
            }
                outPutTextBox2.Text = $"{numberOfGlasses:F1} glasses per day";

        }
    }
}
