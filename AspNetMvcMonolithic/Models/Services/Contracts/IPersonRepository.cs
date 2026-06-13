using AspNetMvcMonolithic.Models.DomainModels.PersonAggrigates;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface IPersonRepository
    {
        Task Insert(Person person);
        Task Update(Person person);
        Task Delete(Person person);
        Task<IEnumerable<Person>> SelectAll();
        Task<Person> SelectById(Guid id);
    }
}
