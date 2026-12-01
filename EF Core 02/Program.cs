using EF_Core_02.Context;

namespace EF_Core_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new EventHubContext();

        }
    }
}
