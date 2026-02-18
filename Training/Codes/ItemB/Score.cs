namespace Training.Codes.ItemB
{
    public class Score
    {
        private string firstName;
        private string lastName;
        private int score;

        public string FirstName
        {
            get 
            {
                 return firstName; 
            }
            set 
            { 
                firstName = value; 
            }
        }

        public string LastName
        {
            get 
            { 
                return lastName; 
            }
            set 
            { 
                lastName = value; 
            }
        }

        public int StudentScore
        {
            get 
            { 
                return score; 
            }
            set 
            { 
                score = value; 
            }
        }

        public Score(string firstName, string lastName, int score)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.score = score;
        }
    }
}