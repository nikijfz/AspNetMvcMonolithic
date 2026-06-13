using AspNetMvcMonolithic.ApplicationServices.Dtos.PersonDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Controllers
{
    public class PersonController : Controller
    {
        #region [- Private Fields() -]
        private readonly IPersonApplicationService _personApplicationService;
        #endregion

        #region [- Ctor() -]
        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }
        #endregion

        #region [- PostAsync() -]

        #region [- Get -]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #region [- Post -]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostPersonDto postPersonDto)
        {
            if (ModelState.IsValid)
            {
                await _personApplicationService.PostAsync(postPersonDto);
                return RedirectToAction(nameof(Index));
            }
            return View(postPersonDto);
        }
        #endregion
        #endregion

        #region [- PutAsync() -]

        #region [- Get -]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }
            var person = await _personApplicationService.GetPersonById(id);
            if (person == null)
            {
                return NotFound();
            }
            var putPersonDto = new PutPersonDto()
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
            };
            return View(putPersonDto);
        }
        #endregion

        #region [- Post -]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PutPersonDto putPersonDto)
        {
            if (id != putPersonDto.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    await _personApplicationService.PutAsync(putPersonDto);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await PersonExists(putPersonDto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(putPersonDto);
        }

        private async Task<bool> PersonExists(Guid id)
        {
            var Person = await _personApplicationService.GetPersonById(id);
            return Person != null;
            //return _personApplicationService.Equals(id);
        }
        #endregion

        #endregion

        #region [- DeleteAsync() -]

        #region [- Get -]
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }
            var personDetail = await _personApplicationService.GetPersonById(id);

            if (personDetail == null)
            {
                return NotFound();
            }

            var deleteDto = new DeletePersonDto
            {
                Id = personDetail.Id,
                FirstName = personDetail.FirstName,
                LastName = personDetail.LastName
            };

            return View(deleteDto);
        }
        #endregion

        #region [- Post -]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto == null || deletePersonDto.Id == Guid.Empty)
            {
                return NotFound();
            }
            await _personApplicationService.DeleteAsync(deletePersonDto);

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #endregion

        #region [- GetAll() -]
        public async Task<IActionResult> Index()
        {
            return View(await _personApplicationService.GetAllPersons());
        }
        #endregion

        #region [- GetById() -]
        public async Task<IActionResult> Details(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var person = await _personApplicationService.GetPersonById(id);
            if (person == null)
            {
                return NotFound();
            }

            return View(person);
        }
        #endregion
    }
}
