using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tempa.Application.Commands.Animals
{
    internal class AnimalCreateCommandHandler : IRequestHandler<AnimalCreateCommand, AnimalCreateResponse>
    {
        private readonly IAnimalRepository _animalRepository;

        public AnimalCreateCommandHandler(IAnimalRepository animalRepository)
        {
            _animalRepository = animalRepository;
        }

        public async Task<AnimalCreateResponse> Handle(AnimalCreateCommand request, CancellationToken cancellationToken)
        {
            var animal = new Animal()
            {
                Name = request.Name,
                Age = request.Age,
                Weight = request.Weight,
                BirthDate = request.BirthDate,
                FarmId = request.FarmId,
                Type = request.Type
            };

           var result= await _animalRepository.CreateAsync(animal,cancellationToken);
            return new AnimalCreateResponse();
        }
    }
}
