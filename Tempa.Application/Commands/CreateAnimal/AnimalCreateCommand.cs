using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Tempa.Application.Commands.Animals
{
    public record AnimalCreateCommand(
        string  Name,
        int Age,
        string Location,
        Guid FarmId,
        string Type,
        decimal Weight,
        DateTime BirthDate

        ) :IRequest<AnimalCreateResponse>;

}