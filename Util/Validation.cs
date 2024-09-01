using System;

namespace ReservationSystem.Util
{
    public static class Validation
    {
        public static bool TryParseFutureDateTime(string input, out DateTime when, out string error)
        {
            if (DateTime.TryParse(input, out when) && when > DateTime.Now)
            {
                error = null;
                return true;
            }
            error = "Invalid or past date/time.";
            return false;
        }

        public static bool TryParsePositiveInt(string input, out int value, out string error)
        {
            if (int.TryParse(input, out value) && value > 0)
            {
                error = null;
                return true;
            }
            error = "Not a positive integer.";
            return false;
        }
    }
}
