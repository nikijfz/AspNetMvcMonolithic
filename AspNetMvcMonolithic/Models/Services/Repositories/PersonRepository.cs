using AspNetMvcMonolithic.Models.DomainModels.PersonAggrigates;
using AspNetMvcMonolithic.Models.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Models.Services.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public PersonRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public Task Insert(Person person)
        {
            try
            {
                _context.Add(person);
                return _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Person person)
        {
            try
            {
                _context.Person.Update(person);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Person person)
        {
            try
            {
                _context.Remove(person);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Select() -]

        #region [- SelectAll() -]
        public async Task<IEnumerable<Person>> SelectAll()
        {
            try
            {
                return await _context.Person.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectById() -]
        public async Task<Person> SelectById(Guid id)
        {
            try
            {
                return await _context.Person.FirstAsync(p => p.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion 

        #endregion
    }
}
