namespace Projekt01
{
    public class Attributes
    {
        public string Name { get; set; }
        public string Type { get; set; } = "int";
        public string Visibility { get; set; } = "+";

        public Attributes() { Name = ""; }
        public Attributes(string name, string type = "int", string visibility = "+")
        {
            Name = name;
            Type = type;
            Visibility = visibility;
        }

        public override string ToString() => $"{Visibility} {Name} : {Type}";
    }
}
