using System.Collections.Generic;

namespace PhoneApp.Classes
{
    public class ButtonPhone : Phone
    {
        private List<string> contacts;
        private int maxContacts;

        public List<string> Contacts
        {
            get { return contacts; }
            set { contacts = value; }
        }

        public int MaxContacts
        {
            get { return maxContacts; }
            set { maxContacts = value; }
        }

        public ButtonPhone() : base()
        {
            maxContacts = 50;
            contacts = new List<string>();
        }

        public ButtonPhone(string model, string number, decimal balance, int maxContacts) : base(model, number, balance)
        {
            this.maxContacts = maxContacts;
            contacts = new List<string>();
        }

        public ButtonPhone(ButtonPhone other) : base(other)
        {
            this.maxContacts = other.maxContacts;
            this.contacts = new List<string>(other.contacts);
        }

        public override string GetNumberInfo()
        {
            return $"Кнопочный телефон {Model}, номер: {Number}";
        }

        public override string CheckBalance()
        {
            return $"Баланс кнопочного телефона {Model}: {Balance} руб.\nКонтактов: {contacts.Count}/{maxContacts}";
        }

        public override string ShowInfo()
        {
            return $"Кнопочный телефон\nМодель: {Model}\nНомер: {Number}\nБаланс: {Balance} руб.\nКонтактов: {contacts.Count}/{maxContacts}";
        }

        public string TypeText(string input)
        {
            string[] keys = { " ", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz" };
            string result = "";
            int i = 0;

            while (i < input.Length)
            {
                char current = input[i];
                if (current == '#') break;
                if (current == '*')
                {
                    if (result.Length > 0) result = result.Remove(result.Length - 1);
                    i++;
                    continue;
                }
                if (current == '0')
                {
                    result += ' ';
                    i++;
                    continue;
                }
                if (current >= '2' && current <= '9')
                {
                    int digit = current - '0';
                    int count = 1;
                    while (i + count < input.Length && input[i + count] == current) count++;

                    int maxPresses = (digit == 7 || digit == 9) ? 4 : 3;
                    if (count > maxPresses) count = maxPresses;

                    result += keys[digit][count - 1];
                    i += count;
                }
                else i++;
            }

            return $"Ввод: {input} → Текст: \"{result}\"";
        }

        public string SaveContact(string name, string number)
        {
            if (contacts.Count >= maxContacts)
                return $"Ошибка: Телефонная книга переполнена! Максимум {maxContacts} контактов.";

            string contact = $"{name}: {number}";
            contacts.Add(contact);
            return $"Контакт '{name}' сохранен! Свободно: {maxContacts - contacts.Count}";
        }
    }
}