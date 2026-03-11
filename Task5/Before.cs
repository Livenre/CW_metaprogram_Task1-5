//using System;
//using System.Collections.Generic;
//using System.Text;

//// Task 5 before
//var c = new MiniContainer();
//c.Register<ILogger>(_ => new ConsoleLogger(), Lifetime.Singleton);
//c.Register<IService>(x => new Service(
//x.Resolve<IRepo>(), x.Resolve<ILogger>()), Lifetime.Scoped);

