namespace Projekt01
{
    public class Operations
    {
        public string Name { get; set; }
        public string ReturnType { get; set; } = "void";
        public string Visibility { get; set; } = "+";
        public bool IsAbstract { get; set; } = false;

        public Operations() { Name = ""; }
        public Operations(string name, string returnType = "void", string visibility = "+", bool isAbstract = false)
        {
            Name = name;
            ReturnType = returnType;
            Visibility = visibility;
            IsAbstract = isAbstract;
        }

        public override string ToString() => $"{Visibility} {Name}() : {ReturnType}";
    }
}
