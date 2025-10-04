using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question3
{
    internal class SmsNotificationService : INotificationService
    {
        public void SendNotification()
        {
            Console.WriteLine("The SMS was sent successfully (:");
        }
    }
}
