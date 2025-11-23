using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reinteraface
{
    public interface IReadable
    {
        void Read();
    }

    public interface IWritable : IReadable
    {
        void Write();
    }

    public class FileActions : IWritable
    {
        public void Read()
        {
            Console.WriteLine("1");
        }

        public void Write()
        {
            Console.WriteLine("4");
        }
    }
}
