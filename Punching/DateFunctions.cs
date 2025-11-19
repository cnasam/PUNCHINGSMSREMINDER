using Microsoft.EntityFrameworkCore;
using Punching.DataClass;


namespace Punching
{
    public class DateFunctions
    {
        public static dynamic removeSpecialCharname(string b)
        {
            var name = b.Replace("[", " ").Replace("]", "").Replace("\"", "").Replace("\"", "").Replace("~", "").Replace("`", "").Replace("&", "").Replace("$", "").Replace("*", "").Replace("^", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("_", "").Replace("=", "").Replace("+", "").Replace("<", "").Replace(">", "").Replace("?", "").Replace("|", "").Replace("@", "").Replace("%", "").Replace("!", "").Replace("{", "").Replace("}", "").Replace(":", "").Replace(";", "").Replace("'", "").Replace(".", "").Replace("#", "").Replace(",", "").Replace("/", "").TrimStart(new char[] { '0', '1', '2' }).TrimEnd();
            return name;
        }
        public static DateTime sysdatewithtime(ModelContext db)
        {
            var date = db.Duals.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            var timeonly = date.Result.Select(x => x.SysDate).SingleOrDefault();
            return timeonly;
        }


        public static DateTime sysdatewithouttime(ModelContext db)
        {
            var dateTimeResult = db.Duals.FromSqlRaw("SELECT SYSDATE FROM DUAL;").ToListAsync();

            // Extract the date part from the first (and only) result
            var dateOnly = dateTimeResult.Result.Select(x => x.SysDate).SingleOrDefault();
            var date = dateOnly.Date;
            return (DateTime)date;
        }

    }
}
