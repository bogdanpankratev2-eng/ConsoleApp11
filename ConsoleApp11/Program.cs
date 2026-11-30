using static MyApp.Exployee;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            //var e = new Exployee();
            //Ошибка абстрактный класс нельзя создать!
            var manager = new Manager();
            manager.Name = "Gleb";
            manager.PrintInfo();
            manager.WorkFromHome();

            //intern.WorkFromHome();
            //Ошибка Intern не реалезует IRemoteWork

            var intern = new Intern();
            intern.Name = "Spanch Bob";
            intern.PrintInfo();
        }
    }
}

//
