using Newtonsoft.Json;
using Projekt01.Classes;
using Projekt01.Lines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt01.Import
{
    public class DiagramImporter
    {
        public static (List<ClassObject> Objects, List<ConnectionBase> Connections) Import(string path)
        {
            string json = File.ReadAllText(path);
            var root = JsonConvert.DeserializeObject<ImportRoot>(json)
                       ?? throw new Exception("Neplatný JSON soubor.");

            var objects = new List<ClassObject>();
            var objMap = new Dictionary<string, ClassObject>();

            foreach (var c in root.Classes)
            {
                ClassObject obj = c.ClassType switch
                {
                    "interface" => new InterfaceClass(),
                    "enum" => new EnumerationClass(),
                    "primitive" => new PrimitiveClass(),
                    _ => new ClassObject()
                };

                obj.Name = c.Name;
                obj.ClassType = c.ClassType;
                obj.IsAbstract = c.IsAbstract;
                obj.X = c.X;
                obj.Y = c.Y;
                obj.Width = c.Width;
                obj.Height = c.Height;

                foreach (var a in c.Attributes)
                    obj.Attributes.Add(new Attributes(a.Name, a.Type, a.Visibility));

                foreach (var o in c.Operations)
                    obj.Operations.Add(new Operations(o.Name, o.ReturnType, o.Visibility));

                objects.Add(obj);
                objMap[obj.Name] = obj;
            }

            var connections = new List<ConnectionBase>();
            foreach (var conn in root.Connections)
            {
                if (!objMap.ContainsKey(conn.From) || !objMap.ContainsKey(conn.To))
                    continue;

                var fromObj = objMap[conn.From];
                var toObj = objMap[conn.To];

                ConnectionBase connection = conn.Type switch
                {
                    "AssociationLine" => new AssociationLine(fromObj, toObj),
                    "AggregationLine" => new AggregationLine(fromObj, toObj),
                    "CompositionLine" => new CompositionLine(fromObj, toObj),
                    "GeneralizationLine" => new GeneralizationLine(fromObj, toObj),
                    "RealizationLine" => new RealizationLine(fromObj, toObj),
                    "DependencyLine" => new DependencyLine(fromObj, toObj),
                    _ => new AssociationLine(fromObj, toObj)
                };

                connections.Add(connection);
            }

            return (objects, connections);
        }
    }
}
