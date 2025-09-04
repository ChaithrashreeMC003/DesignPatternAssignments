using DIWithUnity.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIWithUnity
{
    public class MessageSender
    {
        private readonly INotificationService _service;

        public MessageSender(INotificationService service)
        {
            _service = service;
        }

        public void Send(string message)
        {
            _service.Send(message);
        }
    }
}
