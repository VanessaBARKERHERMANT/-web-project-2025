//TODO: Not sure this is necessary? Maybe just a list of categories for each product? Or just a string

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    internal class Category
    {
        public string Name { get; set; }


        public Category(string name)
        {
            this.Name = name;
        }
    }
}
