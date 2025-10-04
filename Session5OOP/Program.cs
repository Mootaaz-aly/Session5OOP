using Session5OOP.Question1;
using Session5OOP.Question2;
using Session5OOP.Question3;
namespace Session5OOP
{
    internal class Program
    {
        public static void SendNotificationMain(INotificationService INS)
        {
            INS.SendNotification();
        }

        static void Main(string[] args)
        {

            #region Question1

            /*Rectangle rec = new Rectangle(5,10);
            rec.DisplayShapeInfo();
            Console.WriteLine("======================================");
            Circle cir = new Circle(3);
            cir.DisplayShapeInfo();*/

            #endregion

            #region Question2

            //Hint for Valid Credintials :
            //username = Mootaaz@2005, pass = 123@abc, role = Developer

            /*IAuthenticationService AS = new BasicAuthenticationService();
            string? username = "Mootaaz@2005", password = "123@abc", role = "Developer";

            Console.WriteLine("UserData:-");
            Console.WriteLine($"UserName: {username} - Password: {password} - Role: {role}");
            Console.WriteLine("===================================================");
            Console.WriteLine($"{(AS.AuthenticateUser(username,password) ? "Authenticated" : "NOT-Authenticated")}");
            Console.WriteLine($"{(AS.AuthorizeUser(username, role) ? "Authorized" : "NOT-Authorized")}");*/

            #endregion

            #region Question3
              
            /*INotificationService INS = new EmailNotificationService();
            SendNotificationMain(INS);
            Console.WriteLine("============================");
            INS = new SmsNotificationService();
            SendNotificationMain(INS);
            Console.WriteLine("============================");
            INS = new PushNotificationService();
            SendNotificationMain(INS);*/

            #endregion
        }
    }
}
