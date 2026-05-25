using System;

namespace Ticket_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }

    internal class Tranee
    {
        public Guid ID { get; } = Guid.NewGuid();

        private string _name = "Undefined";
        public required string Name
        {
            get => _name;
            set
            {
                if (!string.IsNullOrEmpty(value))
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

        public Tranee(string name, int age, double bodyWeight, bool status)
        {
            Name = name;
            if (age > 16 && age < 100)
            {
                Age = age;
            }

            BodyWeight = bodyWeight;
            Status = status;
        }
    }
}