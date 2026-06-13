using AspNetMvcMonolithic.ApplicationServices.Dtos.PersonDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.PersonAggrigates;
using AspNetMvcMonolithic.Models.Services.Contracts;

namespace AspNetMvcMonolithic.ApplicationServices.Services
{
    public class PersonApplicationService : IPersonApplicationService
    {
        #region [- Private Fields() -]
        private readonly IPersonRepository _personRepository;
        #endregion

        #region [- Ctor() -]
        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        #endregion

        #region [- PostPerson() -]
        public Task PostAsync(PostPersonDto postPersonDto)
        {
            var person = new Person()
            {
                FirstName = postPersonDto.FirstName,
                LastName = postPersonDto.LastName,
            };
            return _personRepository.Insert(person);
        }
        #endregion

        #region [- PutPerson() -]
        public async Task PutAsync(PutPersonDto putPersonDto)
        {
            var person = await _personRepository.SelectById(putPersonDto.Id);
            if (person == null)
            {
                throw new Exception("Person Not Found");
            }
            person.FirstName = putPersonDto.FirstName;
            person.LastName = putPersonDto.LastName;
            await _personRepository.Update(person);
        }
        #endregion

        #region [- DeletePerson() -]
        public async Task DeleteAsync(DeletePersonDto deletePersonDto)
        {
            var person = new Person()
            {
                Id = deletePersonDto.Id,
                FirstName = deletePersonDto.FirstName,
                LastName = deletePersonDto.LastName,
            };
            await _personRepository.Delete(person);
        }
        #endregion

        #region [- Get() -]

        #region [- GetAllPersons() -]
        public async Task<List<GetPersonDto>> GetAllPersons()
        {
            var persons = await _personRepository.SelectAll();

            var getPersonsDto = new List<GetPersonDto>();

            foreach (var person in persons)
            {
                var getPersonDto = new GetPersonDto
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                };
                getPersonsDto.Add(getPersonDto);
            }
            return getPersonsDto;
        }
        #endregion

        #region [- GetPersonById() -]
        public async Task<GetPersonDetailDto> GetPersonById(Guid id)
        {
            var person = await _personRepository.SelectById(id);
            if (person == null)
            {
                return null;
            }
            return new GetPersonDetailDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            };
        }
        #endregion 

        #endregion
    }
}
