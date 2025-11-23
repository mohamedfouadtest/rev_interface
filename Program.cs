namespace reinteraface;

internal class Program
{
    static void Main(string[] args)
    {
        //    INotification notification=new email ();
        //    INotification notification1 = new moblie ();
        //    notification.send("message_email");
        //    notification1.send("message_mobile");
        //IBankAccount op=new SavingsAccount();
        //op.depoist(1000);
        //op.Withdraw(100);
        //Console.WriteLine(op.getbalance());
        //IReadable readable = new FileActions();

        //readable.Read();
        //IWritable writable = new FileActions();
        //writable.Write();
        IAttack player = new Player();
        player.Attack();
    }
}