using Md5.Core;
using Md5.Tui;

var application = new Md5ConsoleApplication(new Md5Hasher(), new SystemConsoleAdapter());
application.Run();
