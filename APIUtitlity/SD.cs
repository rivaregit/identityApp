using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIUtitlity
{
    public static class SD
    {
        //cookie

        public static readonly string IdentityAppCookie = "identityappcookie";

        //App claims
        public const string UserId = "uid";
        public const string UserName = "username";
        public const string Name = "name";

        public const string Email = "email";


        //regex

        public const string UserNameRegex = "^[a-zA-Z][a-zA-z0-9]*$";
        // public const string EmailRegex = "^.+@[^\\.].*\\.[a-z]{2,}$";
        public const string EmailRegex = "^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$";

        // App rules
        public const int RequiredPasswordLength = 6;
        public const int MaxFailedccessAttempts = 3;
        public const int DefaultLockoutTimeSpanInDay = 1;

        //Default password
        public const string DefaultPassword = "123456";

        public static string AccountLockedMessage(DateTime endDate)
        {
            DateTime startDate = DateTime.UtcNow;
            TimeSpan difference = endDate - startDate;

            int days = difference.Days;
            int hours = difference.Hours;
            int minutes = difference.Minutes + 1;

            return string.Format("Your account is temporary locked.<br> You should wait {0} day(s), {1} hour(s) and {2} minutes",
                days, hours, minutes);

        }
    }
}
