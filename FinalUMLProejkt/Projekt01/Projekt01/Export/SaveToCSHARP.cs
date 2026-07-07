using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Projekt01.Classes;
using Projekt01.Lines;

namespace Projekt01.Export
{
    public class SaveToCSHARP
    {
        public void Save(List<ClassObject> classes, List<ConnectionBase> connections, string folderPath, string? namespaceName = null)
        {
            string usings = "using System;\nusing System.Collections.Generic;\n\n";

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            foreach (var conn in connections)
            {
                if (conn is GeneralizationLine && conn.From.ClassType == "class" && conn.To.ClassType == "class")
                {
                    conn.To.BaseClass = conn.From.Name;
                }
                else if (conn is RealizationLine && conn.From.ClassType == "interface" && conn.To.ClassType == "class")
                {
                    if (!conn.To.Interfaces.Contains(conn.From.Name))
                        conn.To.Interfaces.Add(conn.From.Name);
                }
            }

            foreach (var cls in classes)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(usings);

                string indent = "";
                if (!string.IsNullOrEmpty(namespaceName))
                {
                    sb.AppendLine($"namespace {namespaceName}");
                    sb.AppendLine("{");
                    indent = "    ";
                }

                string abstractStr = cls.IsAbstract && cls.ClassType == "class" ? "abstract " : "";
                string typeKeyword = cls.ClassType switch
                {
                    "interface" => "interface",
                    "enum" => "enum",
                    _ => "class"
                };

                string inheritance = "";

                if (!string.IsNullOrEmpty(cls.BaseClass))
                {
                    var baseCls = classes.Find(c => c.Name == cls.BaseClass);
                    if (baseCls != null && baseCls.ClassType == "class" && cls.ClassType == "class")
                        inheritance = cls.BaseClass;
                }

                var validInterfaces = new List<string>();
                foreach (var ifaceName in cls.Interfaces)
                {
                    var iface = classes.Find(c => c.Name == ifaceName);
                    if (iface != null && iface.ClassType == "interface" && cls.ClassType == "class")
                        validInterfaces.Add(ifaceName);
                }
                if (validInterfaces.Count > 0)
                    inheritance = string.IsNullOrEmpty(inheritance) ? string.Join(", ", validInterfaces) : inheritance + ", " + string.Join(", ", validInterfaces);

                sb.AppendLine($"{indent}public {abstractStr}{typeKeyword} {cls.Name}" +
                              (string.IsNullOrEmpty(inheritance) ? "" : $" : {inheritance}"));
                sb.AppendLine($"{indent}{{");

                if (cls.ClassType == "enum")
                {
                    for (int i = 0; i < cls.Attributes.Count; i++)
                    {
                        var attr = cls.Attributes[i];
                        sb.Append($"{indent}    {attr.Name}");
                        if (i < cls.Attributes.Count - 1) sb.Append(",");
                        sb.AppendLine();
                    }
                }
                else
                {
                    foreach (var attr in cls.Attributes)
                    {
                        if (cls.ClassType != "interface")
                        {
                            string visibility = attr.Visibility switch
                            {
                                "+" => "public",
                                "-" => "private",
                                "#" => "protected",
                                "~" => "internal",
                                _ => "public"
                            };
                            sb.AppendLine($"{indent}    {visibility} {attr.Type} {attr.Name};");
                        }
                    }

                    foreach (var op in cls.Operations)
                    {
                        string visibility = op.Visibility switch
                        {
                            "+" => "public",
                            "-" => "private",
                            "#" => "protected",
                            "~" => "internal",
                            _ => "public"
                        };

                        if (op.IsAbstract || (cls.IsAbstract && cls.ClassType == "class"))
                            sb.AppendLine($"{indent}    {visibility} abstract {op.ReturnType} {op.Name}();");
                        else
                            sb.AppendLine($"{indent}    {visibility} {op.ReturnType} {op.Name}() {{ }}");
                    }
                }

                sb.AppendLine($"{indent}}}");

                if (!string.IsNullOrEmpty(namespaceName))
                    sb.AppendLine("}");

                string filePath = Path.Combine(folderPath, cls.Name + ".cs");
                File.WriteAllText(filePath, sb.ToString());
            }
        }
    }
}
