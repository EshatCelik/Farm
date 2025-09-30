using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Tempa.Application.Commands.DeleteAnimalById
{
    public sealed record AnimalDeleteCommand(string Id) : IRequest<AnimalDeleteResponse>;
}
