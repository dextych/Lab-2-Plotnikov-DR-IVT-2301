using System;

namespace PhoneApp.Classes
{
    public abstract class Phone
    {
        private int id;
        private string model;
        private string number;
        private decimal balance;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public string Number
        {
            get { return number; }
            set { number = value; }
        }

        public decimal Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public Phone()
        {
            model = "Unknown";
            number = "000000";
            balance = 0;
        }

        public Phone(string model, string number, decimal balance)
        {
            this.model = model;
            this.number = number;
            this.balance = balance;
        }

        public Phone(Phone other)
        {
            this.model = other.model;
            this.number = other.number;
            this.balance = other.balance;
        }

        public virtual string GetNumberInfo()
        {
            return $"Номер телефона: {number}";
        }

        public virtual string CheckBalance()
        {
            return $"Баланс счета: {balance} руб.";
        }

        public abstract string ShowInfo();
    }
}