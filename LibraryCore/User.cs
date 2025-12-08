// LibraryCore/User.cs
namespace LibraryCore
{
    public class User
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public User(string code, string name)
        {
            Code = code;
            Name = name;
        }
    }
}