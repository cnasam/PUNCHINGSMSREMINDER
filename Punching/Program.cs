using Punching;
using Punching.DataClass;


public class program
{
   public static async Task Main() 
    {
        try
        {
            ModelContext db = new ModelContext();
            var todate = DateFunctions.sysdatewithtime(db);
            var todayTime= todate.TimeOfDay;
            //string timeString = "21:15:00"; // Format: HH:mm:ss
            string timeString = "22:29:59"; // Format: HH:mm:ss

            TimeSpan timeSpan = TimeSpan.ParseExact(timeString,"hh\\:mm\\:ss", null);
            Console.WriteLine("Converted TimeSpan: " + timeSpan);

          //  string LogFilePath = @"E:\Scheduled Tasks\punching_sms_night\punching_log.txt";//exception


            // string LogFilePath = @"D:\SCHEDULEDONE";//exception


            List<dynamic> listitem = new List<dynamic> { 1, 6, 9, 10, 19, 100, 191, 197 };//----normal shift


           
            var schedule = (from daily in db.DailyAttends
                            join time in db.TimeTabs on daily.ShiftId equals time.ShiftId

                            join personal in db.EmployPersonalDtls on daily.EmpCode equals personal.EmpCode
                            join master in db.EmployeeMasters on personal.EmpCode equals master.EmpCode

                            where daily.MTime != null && daily.ETime == null &&
                            daily.FirmId == 8 && listitem.Contains(daily.ShiftId) 


                            && master.StatusId == 1 

                            select new
                            {
                                intime = time.InTime,
                                exittime = time.OutTime,
                                empcode = daily.EmpCode,
                                phoneno = personal.ResPhone,
                                contactno = personal.ContPhone,
                                employeename = master.EmpName
                            }).ToList();

            // Write schedule count to log
            //using (StreamWriter writer = new StreamWriter(LogFilePath, true))
            //{
            Console.WriteLine("!!!!! START!!!!!!!!!");
            //writer.WriteLine($"{DateTime.Now} Total no of employees: {schedule.Count}");
            //writer.WriteLine($"{DateTime.Now} server time: {DateTime.Now.ToString()}");
            //writer.WriteLine($"{DateTime.Now} db time: {todate}");


            // Process each item in the schedule
            foreach (var item in schedule)
            {
               


                    var timing = Convert.ToDateTime(item.exittime).AddMinutes(15);
                    //writer.WriteLine($"{DateTime.Now} increment time: {timing}");
                    if (todate >= timing)
                    {
                        var tourEmp = db.HrmTourDtls.Where(x => x.EmpCode == item.empcode && x.FromDt.Value.Date <= todate.Date  &&
                        x.ToDt.Value.Date>= todate.Date).Select(x => x.EmpCode).SingleOrDefault();
                    if (tourEmp == null)
                    {
                        var employeecode = db.PunchingAlerts.Where(x => x.Empcode == Convert.ToString(item.empcode))
                            .SingleOrDefault();
                        if (employeecode != null)
                        {
                            employeecode.Count = (employeecode.Count) + 1;
                            db.SaveChanges();

                            //        //update the count
                        }
                        if (employeecode == null)
                        {

                            var empcode = new PunchingAlert
                            {
                                Empcode = Convert.ToString(item.empcode),
                                TraDt = DateFunctions.sysdatewithtime(db),
                                Count = 1
                            };


                            db.Add(empcode);
                            db.SaveChanges();

                           
                        }
                        var empdata = db.PunchingAlerts.Where(x => x.Empcode == Convert.ToString(item.empcode)).Select(x => x.Count).SingleOrDefault();
                        
                        if (empdata <= 3)
                        {
                            //writer.WriteLine($"{DateTime.Now} After if condition : {todate}");

                            //Messanger.Ultramsg(item.contactno, item.employeename);

                            //============== without function =========================

                            //string apiUrl = "https://api.kaleyra.io/v1/HXIN1757778162IN/messages";

                            string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";


                            //writer.WriteLine($"{DateTime.Now} After api url call : {todate}");

                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + item.contactno;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";

                            string fromNumber = "919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "nonmarking_evening";

                            // string paramsValue = item.employeename;  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";

                            //writer.WriteLine($"{DateTime.Now} before httpclient call : {todate}");

                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&template_name={templateName}&lang_code={langCode}";
                                var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
                                request.Headers.Add("api-key", apiKey);

                                //writer.WriteLine($"{DateTime.Now} before response : {todate}");

                                HttpResponseMessage response = await client.SendAsync(request);

                                //writer.WriteLine($"{DateTime.Now} after response : {response}");

                                string responseBody = await response.Content.ReadAsStringAsync();

                                //writer.WriteLine($"{DateTime.Now} after response body : {responseBody}");
                               
                            }

                        }

                    }
                }



            }

            if (todayTime >= timeSpan ) 
            {
                var removedata = db.PunchingAlerts.ToList();
                db.PunchingAlerts.RemoveRange(removedata);
                db.SaveChanges();
            }



            //}
        }

        catch (Exception ex)
        {

            string LogFilePath = @"E:\Scheduled Tasks\punching_sms_night\punching_log.txt";//exception

            // string LogFilePath = @"D:\SCHEDULEDONE";
            Console.WriteLine(ex.Message);
            using (StreamWriter writer = new StreamWriter(LogFilePath, true))
            {
                Console.WriteLine("!!!!!!!!!EXCEPTION!!!!!!!!!");
                //writer.WriteLine($"{DateTime.Now} scheduler exception: {ex.Message}");
            }

        }
    }
}


