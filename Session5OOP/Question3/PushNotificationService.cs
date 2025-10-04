using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question3
{
    internal class PushNotificationService : INotificationService
    {
        public void SendNotification()
        {
            Console.WriteLine("The Push-Notification was sent successfully (:");
        }
    }
}
