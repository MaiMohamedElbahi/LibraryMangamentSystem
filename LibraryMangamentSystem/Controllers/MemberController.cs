using LibraryMangamentSystem.Models;
using LibraryMangamentSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMangamentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberRepository _memberRepository;
        public MemberController(IMemberRepository memberRepository)
        {
           _memberRepository = memberRepository;
        }
        public IActionResult Index()
        {
            var books = _memberRepository.GetAllMembers();
            return View(books);
        }

        // GET: BookController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: BookController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member book)
        {
            if (ModelState.IsValid)
            {
                _memberRepository.AddMember(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: BookController/Edit/5
        public IActionResult Edit(int id)
        {
            return View();
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member book)
        {
            if (ModelState.IsValid)
            {
                _memberRepository.UpdateMember(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: BookController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: BookController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _memberRepository.DeleteMember(id);
            return RedirectToAction(nameof(Index));

        }
    }
}
