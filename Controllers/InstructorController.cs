using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using InstructorSystem.Data;
using InstructorSystem.Models;

namespace InstructorSystem.Controllers
{
    public class InstructorController : Controller
    {
        private readonly InstructorDbContext _database;
        private readonly PasswordHasher<Instructor> _passwordHasher = new();
        private readonly PasswordHasher<UserAccount> _accountPasswordHasher = new();

        public InstructorController(InstructorDbContext database)
        {
            _database = database;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string emailOrId = model.EmailOrId.Trim();

            UserAccount? account = _database.UserAccounts
                .AsEnumerable()
                .FirstOrDefault(userAccount =>
                    string.Equals(userAccount.InstructorId.Trim(), emailOrId, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(userAccount.Email.Trim(), emailOrId, StringComparison.OrdinalIgnoreCase));

            if (account != null &&
                _accountPasswordHasher.VerifyHashedPassword(
                    account,
                    account.PasswordHash,
                    model.Password) != PasswordVerificationResult.Failed)
            {
                await SignIn(account.InstructorId, account.Email);
                TempData["SuccessMessage"] = "Login successful!";
                return RedirectToAction(nameof(Dashboard));
            }

            Instructor? instructor = _database.Instructors
                .AsEnumerable()
                .FirstOrDefault(instructor =>
                    (string.Equals(instructor.InstructorId.Trim(), emailOrId, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(instructor.Email.Trim(), emailOrId, StringComparison.OrdinalIgnoreCase)) &&
                    instructor.Password != null);

            bool validLogin = false;

            if (instructor != null && !string.IsNullOrWhiteSpace(instructor.Password))
            {
                try
                {
                    validLogin = _passwordHasher.VerifyHashedPassword(
                        instructor,
                        instructor.Password,
                        model.Password) != PasswordVerificationResult.Failed;
                }
                catch (FormatException)
                {
                    // Upgrade a legacy plaintext password once, then use the
                    // hashed value for all future logins.
                    if (instructor.Password == model.Password)
                    {
                        instructor.Password = _passwordHasher.HashPassword(
                            instructor,
                            model.Password);

                        _database.SaveChanges();
                        validLogin = true;
                    }
                }
            }

            if (validLogin)
            {
                await SignIn(instructor!.InstructorId, instructor.Email);
                TempData["SuccessMessage"] = "Login successful!";
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.Message = "Invalid instructor ID/email or password.";
            return View(model);
        }

        private async Task SignIn(string instructorId, string email)
        {
            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, instructorId),
                new Claim(ClaimTypes.Name, instructorId),
                new Claim(ClaimTypes.Email, email)
            };

            ClaimsIdentity identity = new(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // GET: Add Instructor
        public IActionResult Add()
        {
            return View(new InstructorProfileInput());
        }

        // POST: Add Instructor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(InstructorProfileInput profile)
        {
            if (!ModelState.IsValid)
            {
                return View(profile);
            }

            profile.InstructorId = profile.InstructorId.Trim();

            if (string.IsNullOrWhiteSpace(profile.InstructorId))
            {
                ModelState.AddModelError(
                    nameof(profile.InstructorId),
                    "Instructor ID is required.");

                return View(profile);
            }

            if (_database.Instructors.Any(instructor =>
                instructor.InstructorId.ToLower() == profile.InstructorId.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(profile.InstructorId),
                    "Instructor ID already exists.");

                return View(profile);
            }

            string[] nameParts = profile.FullName.Trim().Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            string firstName = nameParts.FirstOrDefault() ?? profile.FullName.Trim();
            string lastName = nameParts.Length > 1
                ? string.Join(" ", nameParts.Skip(1))
                : "";

            _database.Instructors.Add(new Instructor
            {
                InstructorId = profile.InstructorId,
                FirstName = firstName,
                LastName = lastName,
                Age = profile.Age,
                Address = profile.Address,
                Designation = profile.Designation,
                Gender = profile.Gender,
                ContactNumber = profile.ContactNumber,
                Majorship = profile.Majorship,
                BachelorDegree = profile.BachelorDegree,
                Email = profile.Email
            });
            _database.SaveChanges();

            TempData["SuccessMessage"] = "Instructor added successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        // POST: Register
        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.InstructorId = model.InstructorId.Trim();
            model.Email = model.Email.Trim().ToLowerInvariant();

            bool accountExists = _database.UserAccounts.Any(account =>
                account.InstructorId.ToLower() == model.InstructorId.ToLower() ||
                account.Email.ToLower() == model.Email.ToLower());

            bool instructorExists = _database.Instructors.Any(instructor =>
                instructor.InstructorId.ToLower() == model.InstructorId.ToLower() ||
                instructor.Email.ToLower() == model.Email.ToLower());

            if (accountExists || instructorExists)
            {
                ModelState.AddModelError(
                    "InstructorId",
                    "The instructor ID or email is already in use.");

                return View(model);
            }

            UserAccount account = new()
            {
                InstructorId = model.InstructorId,
                Email = model.Email
            };
            account.PasswordHash = _accountPasswordHasher.HashPassword(
                account,
                model.Password);

            _database.UserAccounts.Add(account);
            _database.SaveChanges();

            TempData["SuccessMessage"] = "Registration successful!";
            return RedirectToAction("Login");
        }

        // GET: Dashboard
        [Authorize]
        public IActionResult Dashboard(string? search)
        {
            IEnumerable<Instructor> instructors = _database.Instructors.ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                instructors = instructors.Where(instructor =>
                    string.Join(" ",
                        instructor.InstructorId,
                        instructor.FirstName,
                        instructor.LastName,
                        instructor.Address,
                        instructor.Gender,
                        instructor.Age,
                        instructor.BachelorDegree,
                        instructor.Designation,
                        instructor.Majorship,
                        instructor.Email)
                    .Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            ViewData["Search"] = search;
            ViewData["TotalCount"] = _database.Instructors.Count();
            return View("Welcome", instructors);
        }

        // GET: Edit Instructor
        [HttpGet]
        public IActionResult Edit(string id)
        {
            Instructor? instructor = _database.Instructors.Find(id);

            if (instructor == null)
            {
                return NotFound();
            }

            return View(new InstructorEditModel
            {
                InstructorId = instructor.InstructorId,
                FirstName = instructor.FirstName,
                LastName = instructor.LastName,
                Age = instructor.Age,
                Address = instructor.Address,
                Designation = instructor.Designation,
                Gender = instructor.Gender,
                ContactNumber = instructor.ContactNumber,
                Majorship = instructor.Majorship,
                BachelorDegree = instructor.BachelorDegree,
                Email = instructor.Email
            });
        }

        // POST: Edit Instructor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(InstructorEditModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Instructor? instructor = _database.Instructors.Find(model.InstructorId);

            if (instructor == null)
            {
                return NotFound();
            }

            bool duplicateEmail = _database.Instructors.Any(i =>
                i.Email == model.Email && i.InstructorId != model.InstructorId);

            if (duplicateEmail)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already in use.");
                return View(model);
            }

            instructor.FirstName = model.FirstName;
            instructor.LastName = model.LastName;
            instructor.Age = model.Age;
            instructor.Address = model.Address;
            instructor.Designation = model.Designation;
            instructor.Gender = model.Gender;
            instructor.ContactNumber = model.ContactNumber;
            instructor.Majorship = model.Majorship;
            instructor.BachelorDegree = model.BachelorDegree;
            instructor.Email = model.Email;

            _database.SaveChanges();
            TempData["SuccessMessage"] = "Instructor updated successfully.";

            return RedirectToAction(nameof(Dashboard));
        }

        // POST: Delete Instructor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            Instructor? instructor = _database.Instructors.Find(id);

            if (instructor == null)
            {
                return NotFound();
            }

            _database.Instructors.Remove(instructor);
            _database.SaveChanges();
            TempData["SuccessMessage"] = "Instructor deleted successfully.";

            return RedirectToAction(nameof(Dashboard));
        }

        // POST: Dashboard
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Dashboard(Instructor instructor)
        {
            if (!ModelState.IsValid)
            {
                return View("Welcome", _database.Instructors.ToList());
            }

            bool instructorExists = _database.Instructors.Any(i =>
                i.InstructorId == instructor.InstructorId);

            if (instructorExists)
            {
                ModelState.AddModelError(
                    "InstructorId",
                    "Instructor ID already exists.");

                return View("Welcome", _database.Instructors.ToList());
            }

            instructor.Password = _passwordHasher.HashPassword(
                instructor,
                instructor.Password);

            _database.Instructors.Add(instructor);
            _database.SaveChanges();
            TempData["SuccessMessage"] = "Instructor added successfully.";

            return RedirectToAction(nameof(Dashboard));
        }
    }
}