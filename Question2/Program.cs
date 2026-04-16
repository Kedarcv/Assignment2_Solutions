using System;

namespace Question2 {
    class Program {
        static void Main() {
            Console.WriteLine("--- Banking Application ---");
            BankAccount savings = new SavingsAccount { AccountNumber="S01", HolderName="Alice", Balance=100 };
            BankAccount checking = new CheckingAccount { AccountNumber="C01", HolderName="Bob", Balance=50 };
            
            savings.Deposit(20);
            savings.Withdraw(60); 
            savings.Withdraw(10); 
            
            checking.Withdraw(100); 
            checking.Withdraw(200); 
        }
    }
    
    class BankAccount {
        public string AccountNumber { get; set; } = "";
        public string HolderName { get; set; } = "";
        public decimal Balance { get; set; }
        
        public void Deposit(decimal amount) {
            Balance += amount;
            Console.WriteLine($"{HolderName} deposited {amount:C}. New Balance: {Balance:C}");
        }
        
        public virtual void Withdraw(decimal amount) {
            if(Balance >= amount) {
                Balance -= amount;
                Console.WriteLine($"{HolderName} withdrew {amount:C}. New Balance: {Balance:C}");
            } else {
                Console.WriteLine($"{HolderName} failed to withdraw {amount:C}. Insufficient funds.");
            }
        }
    }
    
    class SavingsAccount : BankAccount {
        public override void Withdraw(decimal amount) {
            if(Balance - amount < 50) {
                Console.WriteLine($"Savings {HolderName}: Cannot withdraw {amount:C}. Minimum balance must be $50.");
            } else {
                base.Withdraw(amount);
            }
        }
    }
    
    class CheckingAccount : BankAccount {
        public override void Withdraw(decimal amount) {
            if(Balance - amount < -200) {
                Console.WriteLine($"Checking {HolderName}: Overdraft limit exceeded. Cannot withdraw {amount:C}.");
            } else {
                Balance -= amount;
                Console.WriteLine($"{HolderName} withdrew {amount:C}. New Balance: {Balance:C}");
            }
        }
    }
}