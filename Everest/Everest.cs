using System;
using System.Reflection;
class Everest{

    public static bool Check(string str)
    {
        dynamic fuji = CreateInstanceFromAssembly("AWS.Horizon.Fuji", "FujiLibrary");
        dynamic matterhorn = CreateInstanceFromAssembly("AWS.Horizon.Matterhorn", "MatterhornLibrary");
        return fuji.Check(str) || matterhorn.Check(str) || str == "everest";
    }

    private static dynamic CreateInstanceFromAssembly(string assemblyName, string typeName)
    {
        var assembly = Assembly.Load(assemblyName);
        foreach (var type in assembly.GetTypes())
        {
            if (type.Name == typeName)
            {
                return Activator.CreateInstance(type);
            }
        }
        throw new InvalidOperationException($"Type {typeName} not found in assembly {assemblyName}");
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}