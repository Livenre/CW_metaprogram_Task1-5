using System;
using System.Collections.Generic;
using System.Text;

UserServise u1 = new UserServise(new SqlRepo(), new ConsoleLogger());
UserServise u2 = new UserServise(new APIRepo(), new NonConsoleLogger());
UserServise u3 = new UserServise(new MySqlRepo(), new ConsoleLogger());
u1.Run();
u2.Run();
u3.Run();

    public interface IRepo
    {
        string GetUserName();
    }

    public interface ILogger
    {
        void Log(string massage);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string massage)
        {
            Console.WriteLine($"[Log]: {massage}");
        }
    }
    public class NonConsoleLogger : ILogger
    {
        public void Log(string massage)
        {
            Console.WriteLine($"[Non Log]: {massage}");
        }
    }

    public class SqlRepo : IRepo
    {
        public string GetUserName()
        {
            return "Student Name";
        }
    }
    public class MySqlRepo : IRepo
    {
        public string GetUserName()
        {
            return "My Sql Student Name";
        }
    }

    public class APIRepo : IRepo
    {
        public string GetUserName()
        {
            return "API Student Name";
        }
    }

    public class UserServise
    {
        private readonly IRepo _repo;
        private readonly ILogger _log;

        public UserServise(IRepo repo, ILogger log)
        {
            _repo = repo;
            _log = log;
        }

        public void Run()
        {
            _log.Log(_repo.GetUserName());

        }
    }




    

    




