/////Абстрактный класс - это "шаблон" с общим состоянием и
///готовой логикой!
namespace MyApp
{
    public abstract class Exployee
    {
        public string Name { get; set; }
        public abstract decimal CalculateSalary();

        public void PrintInfo()
        {
            Console.WriteLine($"{Name}:{CalculateSalary()}");
        }
        
        /// ///Интерфейс - это контракт - способность: умеет работать удаленно!
        
        public interface IRemoteWork
        {
            void WorkFromHome();
        }
        public class Manager : Exployee, IRemoteWork
        {
            public override decimal CalculateSalary() => 100_100;

            public void WorkFromHome()
            {
                Console.WriteLine($"{Name} работает на дому!! ");
            }



        }
        public class Intern : Exployee
        {
            public override decimal CalculateSalary() => 30_000;
            
        }
    }
}