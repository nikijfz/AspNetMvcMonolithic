using AspNetMvcMonolithic.ApplicationServices.Dtos.PersonDtos;

namespace AspNetMvcMonolithic.ApplicationServices.Services.Contracts
{
    public interface IPersonApplicationService
    {
        Task PostAsync(PostPersonDto postPersonDto);
        Task PutAsync(PutPersonDto putPersonDto);
        Task DeleteAsync(DeletePersonDto deletePersonDto);
        Task<List<GetPersonDto>> GetAllPersons();
        Task<GetPersonDetailDto> GetPersonById(Guid id);
    }
}
