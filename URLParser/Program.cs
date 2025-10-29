namespace URLParser
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter a URL:");
            string url = Console.ReadLine();

            string protocol = "";
            string server = "";
            string resource = "";

            int protocolIndex = url.IndexOf("://");
            if (protocolIndex != -1)
            {
                protocol = url.Substring(0, protocolIndex);
                url = url.Substring(protocolIndex + 3);
            }
            
            int slashIndex = url.IndexOf('/');
            if (slashIndex != -1)
            {
                server = url.Substring(0, slashIndex);
                resource = url.Substring(slashIndex + 1);
            }
            else
            {
                server = url;
                resource = "";
            }
            
            Console.WriteLine("Protocol: {0}", string.IsNullOrEmpty(protocol) ? "" : protocol);
            Console.WriteLine("Server: {0}", server);
            Console.WriteLine("Resource: {0}", string.IsNullOrEmpty(resource) ? "" : resource);
        }
    }
}