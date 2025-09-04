using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIWithUnity.Notifications
{
    public interface INotificationService
    {
        void Send(string message);
    }
}
