using LibraryMangamentSystem.Models;
using LibraryMangamentSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMangamentSystem.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBorrowRepository _borrowRepository;
        public BorrowController(IBorrowRepository borrowRepository)
        {
            _borrowRepository = borrowRepository;
        }
        public IActionResult Index(string ?Status)
        {
            var books = _borrowRepository.FilterBorrows(Status);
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
        public IActionResult Create(Borrow book)
        {
            if (ModelState.IsValid)
            {
                _borrowRepository.AddBorrow(book);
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
        public IActionResult Edit(int id, Borrow book)
        {
            if (ModelState.IsValid)
            {
                _borrowRepository.UpdateBorrow(book);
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
            _borrowRepository.DeleteBorrow(id);
            return RedirectToAction(nameof(Index));

        }
    }
}
