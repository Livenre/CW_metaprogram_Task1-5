//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Task3
//{
//    internal class Before
//    {

//        // Task 3 before
//        public class UserService
//        {
//            public void Run(IServiceProvider provider)
//            {
//                var repo = (IRepo)provider.GetService(typeof(IRepo))!;
//                var logger = (ILogger)provider.GetService(typeof(ILogger))!;
//                logger.Log("Run");
//            }
//        }

//    }
//}
