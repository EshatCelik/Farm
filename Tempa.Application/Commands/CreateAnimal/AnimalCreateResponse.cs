using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tempa.Application.Commands.Animals
{
    public record AnimalCreateResponse
    {
        public string Message { get; set; } = "Hayvan kaydedildi";
    }
}
