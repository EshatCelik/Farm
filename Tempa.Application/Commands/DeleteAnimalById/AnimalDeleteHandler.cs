using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tempa.Application.Commands.Animals;

namespace Tempa.Application.Commands.DeleteAnimalById
{
    public class AnimalDeleteHandler : IRequestHandler<AnimalDeleteCommand, AnimalDeleteResponse>
    {
        private readonly IAnimalRepository _animalRepository;

        public AnimalDeleteHandler(IAnimalRepository animalRepository)
        {
            _animalRepository = animalRepository;
        }

        public async Task<AnimalDeleteResponse> Handle(AnimalDeleteCommand request, CancellationToken cancellationToken)
        {
            var animal = await _animalRepository.GetById(Guid.Parse(request.Id));
            if (animal == null)
            {
                return new AnimalDeleteResponse { Message = "Hayvan bulunamadı" };
            }
            _ = _animalRepository.DeleteAsync(animal);
            return new AnimalDeleteResponse { Message = "hayvan Silindi" };
        }
    }
}
