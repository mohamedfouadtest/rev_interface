using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reinteraface
{
    
    public interface INotification
    {
        void send(string message);
    }
    public class email : INotification
    {
        public void send(string message)
        {
            Console.WriteLine( $"massage+{message}");
        }
    }
    public class moblie : INotification
    {
        public void send(string message)
        {
            Console.WriteLine($"massage+{message}");

        }
    }


}
