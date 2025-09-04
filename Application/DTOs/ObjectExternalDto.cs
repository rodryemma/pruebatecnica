using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.DTOs
{
    public class ObjectExternalDto
    {
        public string id { get; set; }
        public string name { get; set; }
        public Dictionary<string, JsonElement> data { get; set; }

    }
        
}
