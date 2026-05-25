using System;

namespace Ticket_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }

    internal class Trainee
    {
        public Guid ID { get; } = Guid.NewGuid();

        private string _name = "Undefined";
        public string Name
        {
            get => _name;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
                else
                {
                    throw new ArgumentNullException("Name cannot be null or empty.");
                }
            }
        }

        public int Age { get; }

        public double BodyWeight
        {
            get; 
            set
            {
                if(value > 40)
                {
                    field = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("BodyWeight must be greater than 40.");
                }
            }
        }
        public bool Status { get; set; } = true;

        public Trainee(string name, int age, double bodyWeight)
        {
            Name = name;
            if (age > 16 && age < 100)
            {
                Age = age;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Age must be between 16 and 100.");
            }

            BodyWeight = bodyWeight;
        }
    }
}