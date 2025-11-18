using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppTest.Model
{
    public class InputModel
    {
        [Required]
        [RegularExpression(@"^\d+([.,]\d+)?$", ErrorMessage = "Input Must be Numbers.")]
        public string numbers { get; set; }
        public int originNumbers { get; set; }
        public int reverseNumbers { get; set; }
    }
}
