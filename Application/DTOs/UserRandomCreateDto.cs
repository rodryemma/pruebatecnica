using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UserRandomCreateDto
    {
        public IEnumerable<ResultCreate> results { get; set; }

    }

    public class ResultCreate
    {
        public Name name { get; set; }
        public Login login { get; set; }
    }

    public class LoginCreate
    {
        public string uuid { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string salt { get; set; }
        public string md5 { get; set; }
        public string sha1 { get; set; }
        public string sha256 { get; set; }
    }

    public class NameCreate
    {
        public string title { get; set; }
        public string first { get; set; }
        public string last { get; set; }
    }
}
