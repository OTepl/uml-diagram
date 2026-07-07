using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Projekt01.Classes;
using Projekt01.Lines;

namespace Projekt01.Export
{
    public class SaveToJSON
    {
        public void Save(List<ClassObject> classes, List<ConnectionBase> connections, string path)
        {
            var exportObject = new
            {
                Classes = classes.ConvertAll(c => new
                {
                    c.Name,
                    c.ClassType,
                    c.IsAbstract,
                    c.X,
                    c.Y,
                    c.Width,
                    c.Height,
                    Attributes = c.Attributes.ConvertAll(a => new
                    {
                        a.Name,
                        a.Type,
                        a.Visibility
                    }),
                    Operations = c.Operations.ConvertAll(o => new
                    {
                        o.Name,
                        o.ReturnType,
                        o.Visibility
                    })
                }),
                Connections = connections.ConvertAll(conn => new
                {
                    From = conn.From.Name,
                    To = conn.To.Name,
                    Type = conn.GetType().Name
                })
            };

            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            string json = JsonConvert.SerializeObject(exportObject, settings);
            File.WriteAllText(path, json);
        }
    }
}
