using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reinteraface
{
    public interface IMovable
    {
        void Move();
    }

    public interface IAttack
    {
        void Attack();

    }

    public class Player : IMovable, IAttack
    {
         void IAttack.Attack()
        {
            Console.WriteLine("must attact");
        }

        public void Move()
        {
            Console.WriteLine("must move");
        }

      

        //public void print()
        //{
        //    Console.WriteLine("hello");
        //}
    }
}