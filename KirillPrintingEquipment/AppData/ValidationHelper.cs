using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace KirillPrintingEquipment.AppData
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string Email)
        {
            if (string.IsNullOrEmpty(Email))
            {
                return false;
            }

            string Pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(Email, Pattern);
        }

        public static bool IsValidPhone(string Phone)
        {
            if (string.IsNullOrEmpty(Phone))
            {
                return false;
            }

            string CleanPhone = Phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return CleanPhone.Length == 11 && CleanPhone.All(char.IsDigit);
        }

        public static bool IsValidDecimal(string Value)
        {
            decimal Result;
            string NormalizedValue = Value.Replace('.', ',');
            return decimal.TryParse(NormalizedValue, out Result);
        }

        public static bool IsValidInteger(string Value)
        {
            int Result;
            return int.TryParse(Value, out Result);
        }
    }
}
