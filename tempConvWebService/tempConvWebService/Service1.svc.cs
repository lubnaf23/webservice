using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace tempAndStringService
{
   
    public class Service1 : IService1
    {
        public int c2f(int c)
        {
            return (c * 9 / 5) + 32;
        }

        public int f2c(int f)
        {
            return (f - 32) * 5 / 9;
        }

        public string sort(string s)
        {
            var numbers = s.Split(',').Select(n => float.Parse(n.Trim())).OrderBy(n => n).ToList();

            return string.Join(", ", numbers);
        }

    }
}
