using System.IO;
using SharpMonoInjector;
using System;

namespace InjectorUnity
{
    class Program
    {
        static void Main(string[] args)
        {
            string process = "Risk of Rain 2";
            string dll = "ror2items.dll";

            string @namespace = "Hack";
            string @classname = "Loader";
            string @methodname_inject = "Init";
            //string @methodname_eject = "Unload";

            Injector injector = new Injector(process);

            byte[] assembly = File.ReadAllBytes(dll);

            IntPtr address = injector.Inject(assembly, @namespace, @classname, @methodname_inject);

            //Console.ReadLine();
            //injector.Eject(address, @namespace, @classname, @methodname_eject);
        }
    }
}
