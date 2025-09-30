using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehberUygulamasi.Data;
using RehberUygulamasi.DTOs;
using RehberUygulamasi.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RehberUygulamasi.Controllers
{
    public class PersonController : Controller
    {
        private readonly RehberDbContext _context;

        public PersonController(RehberDbContext context)
        {
            _context = context;
        }

        // GET: Person (Listeleme Sayfası)
        public async Task<IActionResult> Index()
        {
            var persons = await _context.Persons
                .Include(p => p.Phones)
                .Include(p => p.Addresses)
                .Select(p => new PersonListDto
                {
                    Id = p.Id,
                    FullName = p.FirstName + " " + p.LastName,
                    Email = p.Email,
                    FirstPhoneNumber = p.Phones.OrderBy(ph => ph.Id).Select(ph => ph.Number).FirstOrDefault(),
                    FirstAddressCity = p.Addresses.OrderBy(a => a.Id).Select(a => a.City).FirstOrDefault()
                }).ToListAsync();

            return View(persons);
        }

        // GET: Person/Details/5 (Detay Sayfası)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var person = await _context.Persons
                .Include(p => p.Phones)
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (person == null) return NotFound();

            var personDetailDto = new PersonDetailDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Email = person.Email,
                Phones = person.Phones.Select(phone => new PhoneDto { Id = phone.Id, Number = phone.Number }).ToList(),
                Addresses = person.Addresses.Select(address => new AddressDto { Id = address.Id, City = address.City, FullAddress = address.FullAddress }).ToList()
            };

            return View(personDetailDto);
        }

        // GET: Person/Create (Yeni Kişi Formunu Göster)
        public IActionResult Create()
        {
            var dto = new PersonCreateUpdateDto();
            dto.Phones.Add(new PhoneInputDto());
            dto.Addresses.Add(new AddressInputDto());
            return View(dto);
        }

        // POST: Person/Create (Yeni Kişiyi Kaydet)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PersonCreateUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var person = new Person
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Phones = dto.Phones.Select(p => new Phone { Number = p.Number }).ToList(),
                    Addresses = dto.Addresses.Select(a => new Address { City = a.City, FullAddress = a.FullAddress }).ToList()
                };
                _context.Add(person);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Person/Edit/5 (Düzenleme Formunu Göster)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var person = await _context.Persons
                .Include(p => p.Phones)
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null) return NotFound();

            var dto = new PersonCreateUpdateDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Email = person.Email,
                Phones = person.Phones.Select(p => new PhoneInputDto { Number = p.Number }).ToList(),
                Addresses = person.Addresses.Select(a => new AddressInputDto { City = a.City, FullAddress = a.FullAddress }).ToList()
            };

            return View(dto);
        }

        // POST: Person/Edit/5 (Düzenlemeyi Kaydet) - TAMAMEN DÜZELTİLMİŞ HALİ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PersonCreateUpdateDto dto)
        {
            if (id != dto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var personToUpdate = await _context.Persons
                    .Include(p => p.Phones)
                    .Include(p => p.Addresses)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (personToUpdate == null) return NotFound();

                // 1. Ana bilgileri güncelle
                personToUpdate.FirstName = dto.FirstName;
                personToUpdate.LastName = dto.LastName;
                personToUpdate.Email = dto.Email;

                // 2. Mevcut telefon listesini TEMİZLE
                personToUpdate.Phones.Clear();
                // 3. Formdan gelen YENİ telefon listesini ekle
                foreach (var phoneDto in dto.Phones)
                {
                    personToUpdate.Phones.Add(new Phone { Number = phoneDto.Number });
                }

                // 4. Mevcut adres listesini TEMİZLE
                personToUpdate.Addresses.Clear();
                // 5. Formdan gelen YENİ adres listesini ekle
                foreach (var addressDto in dto.Addresses)
                {
                    personToUpdate.Addresses.Add(new Address { City = addressDto.City, FullAddress = addressDto.FullAddress });
                }

                // Değişiklikleri kaydet
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Person/Delete/5 (Silme Onay Sayfasını Göster)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var person = await _context.Persons
                .Include(p => p.Phones)
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (person == null) return NotFound();

            return View(person);
        }

        // POST: Person/Delete/5 (Silme İşlemini Gerçekleştir)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person != null)
            {
                _context.Persons.Remove(person);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // --- DETAY SAYFASINDAN TELEFON/ADRES EKLEME/SİLME METOTLARI ---

        // GET: Person/AddPhone/5
        public IActionResult AddPhone(int personId)
        {
            var phoneDto = new PhoneCreateDto { PersonId = personId };
            return View(phoneDto);
        }

        // POST: Person/AddPhone
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPhone(PhoneCreateDto phoneDto)
        {
            if (ModelState.IsValid)
            {
                var newPhone = new Phone { Number = phoneDto.Number, PersonId = phoneDto.PersonId };
                _context.Phones.Add(newPhone);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = phoneDto.PersonId });
            }
            return View(phoneDto);
        }

        // GET: Person/AddAddress/5
        public IActionResult AddAddress(int personId)
        {
            var dto = new AddressCreateDto { PersonId = personId };
            return View(dto);
        }

        // POST: Person/AddAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(AddressCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                var newAddress = new Address { City = dto.City, FullAddress = dto.FullAddress, PersonId = dto.PersonId };
                _context.Addresses.Add(newAddress);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = dto.PersonId });
            }
            return View(dto);
        }

        // POST: Person/DeletePhone
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhone(int phoneId, int personId)
        {
            var phone = await _context.Phones.FindAsync(phoneId);
            if (phone != null)
            {
                _context.Phones.Remove(phone);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = personId });
        }

        // POST: Person/DeleteAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAddress(int addressId, int personId)
        {
            var address = await _context.Addresses.FindAsync(addressId);
            if (address != null)
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = personId });
        }

        private bool PersonExists(int id)
        {
            return _context.Persons.Any(e => e.Id == id);
        }
    }
}