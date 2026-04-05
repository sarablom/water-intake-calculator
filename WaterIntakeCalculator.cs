using SuperCalculator.Enums;


namespace SuperCalculator
{
    public class WaterIntakeCalculator
    {
        private Person person;

        public WaterIntakeCalculator(Person person)
        {
            this.person = person;
        }

        public double Calculate()
        {
            // Calculate base water intake - create a method that returns the appropriate multiplier for each factor
            // Adjust per weight
            // baseIntake = 33 ml / kg of body weight
            double baseIntake = 33;
            double calculatedIntake = baseIntake * person.GetWeight();

            // gender
            //Adjust per gender
            // Male increate by 10%
            // Female decrease intake by 10%
            if (person.GetGender() == Gender.Male)
                calculatedIntake *= 1.1;
            else
                calculatedIntake *= 0.9;

            // Adjust by age
            // Increase by 10% for people under 30
            // Decrease by 10% for adults over 55
            // No adjustment between 30 and 55

            int age = person.GetAge();
            if (age < 30)
                calculatedIntake *= 1.1;
            else if (age > 55)
                calculatedIntake *= 0.9;

            // Adjust by height
            // increase intake by 5% if taller than 175cm
            // decrease by 5% if shorter than 160cm
            // no adjustment between 160 and 175 cm
            int height = person.GetHeight();
            if (height > 175)
                calculatedIntake *= 1.05;
            else if (height < 160)
                calculatedIntake *= 0.95;


            //Adjust by acitivy level
            // Low  - no adjustment
            // Medium increase by 20%
            // High + increase by 50%         
            switch (person.GetActivityLevel())
            {
                case ActivityLevel.Medium:
                    calculatedIntake *= 1.2;
                    break;
                case ActivityLevel.High:
                    calculatedIntake *= 1.5;
                    break;
            }

            return calculatedIntake; 
        }
    }
}