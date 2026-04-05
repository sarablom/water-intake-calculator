using SuperCalculator.Enums;

namespace SuperCalculator

{
    public class Person
    {
        private string name;
        private int age;
        private int heightInCm;
        private int weightInKg;
        private Gender gender;
        private ActivityLevel activityLevel;

        public string GetName() => name;
        public void SetName(string value) => name = value;

        public int GetAge() => age;
        public void SetAge(int value) => age = value;

        public int GetHeight() => heightInCm;
        public void SetHeight(int value) => heightInCm = value;

        public int GetWeight() => weightInKg;
        public void SetWeight(int value) => weightInKg = value;

        public Gender GetGender() => gender;
        public void SetGender(Gender value) => gender = value;

        public ActivityLevel GetActivityLevel() => activityLevel;
        public void SetActivityLevel(ActivityLevel value) => activityLevel = value;
    }
}