using System;
using System.Threading.Tasks;


namespace Punching
{
    public  class Messanger
    {
        public static async Task Ultramsg(string phonenumber,string empname)
        {


            try
            {
                string LogFilePath = @"E:\Scheduled Tasks\punching_sms\punching_log.txt";
                using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now} Beginning of Api to Api");
                }

                string apiUrl = "https://api.kaleyra.io/v1/HXIN1757778162IN/messages";

                using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now} After of Api to Api");
                }

                string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                string channel = "whatsapp";
                string toNumber = "918606267282";
               // string toNumber = "919562178766";

                string fromNumber = "917034622111";
                string messageType = "template";
                string templateName = "punching_reminder";
                string paramsValue = empname;  //"Dear Member Please enter your registered number with us"
                string langCode = "en";
                // string callbackUrl = "https://trees.free.beeceptor.com";

                using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now} Before Httpclient");
                }
                using (HttpClient client = new HttpClient())
                {
                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&template_name={templateName}&params={paramsValue}&lang_code={langCode}";
                    var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
                    request.Headers.Add("api-key", apiKey);
                    using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                    {
                        writer.WriteLine($"{DateTime.Now} Before request generate");
                    }

                    HttpResponseMessage response = await client.SendAsync(request);
                    string responseBody = await response.Content.ReadAsStringAsync();
                    
                    using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                    {
                        writer.WriteLine($"{DateTime.Now} After response body");
                    }
                    Console.WriteLine(responseBody);
                }

                using (StreamWriter writer = new StreamWriter(LogFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now} After Httpclient");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }


        }
    }
}
