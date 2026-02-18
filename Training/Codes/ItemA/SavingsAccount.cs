namespace Training.Codes.ItemA
{
    public class SavingsAccount
    {
    
        private static double annualInterestRate;

        private double savingsBalance;


        public SavingsAccount(double initialBalance)
        {
            savingsBalance = initialBalance;
        }


        public void CalculateMonthlyInterest()
        {
            double monthlyInterest = savingsBalance * annualInterestRate / 12;
            savingsBalance += monthlyInterest;
        }

        public static void ModifyInterestRate(double newRate)
        {
            annualInterestRate = newRate;
        }

        public double GetBalance()
        {
            return savingsBalance;
        }
    }
}
