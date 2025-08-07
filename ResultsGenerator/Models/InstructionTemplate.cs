using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResultsGenerator.Models
{
    public class InstructionTemplate
    {
        public string Name { get; set; }
        public string Content { get; set; }

        public InstructionTemplate()
        {
            // Default constructor
        }

        public InstructionTemplate(string name, string content)
        {
            Name = name;
            Content = content;
        }

        public override string ToString()
        {
            return Name;
        }
    }
} 