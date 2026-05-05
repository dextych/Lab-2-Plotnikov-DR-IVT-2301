using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.ButtonPhoneRepository
{
    public static class ButtonPhoneRead
    {
        public static ButtonPhone GetById(int id, string model, string number, decimal balance)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                ButtonPhone bp = new ButtonPhone(model, number, balance, 50);
                bp.Id = id;
                bp.Contacts = ButtonPhoneGetContacts.GetContacts(id);
                return bp;
            }
        }
    }
}