using LMSystem.Models;
using LMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Books - Home/Listing page for administrators
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books13
                .Select(b => new BookListItemViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublishedDate = b.PublishedDate,
                    IsAvailable = b.IsAvailable,
                    ActiveBorrowRecordId = _context.BorrowRecords13
                        .Where(br => br.BookId == b.BookId && br.ReturnDate == null)
                        .Select(br => (int?)br.BorrowRecordId)
                        .FirstOrDefault()
                })
                .OrderBy(b => b.Title)
                .ToListAsync();

            var activeBorrows = await _context.BorrowRecords13
                .Include(br => br.Book)
                .Where(br => br.ReturnDate == null)
                .OrderBy(br => br.BorrowDate)
                .ToListAsync();

            var recentRecords = await _context.BorrowRecords13
                .Include(br => br.Book)
                .OrderByDescending(br => br.ReturnDate ?? br.BorrowDate)
                .Take(6)
                .ToListAsync();

            var dashboard = new DashboardViewModel
            {
                TotalBooks = books.Count,
                AvailableBooks = books.Count(b => b.IsAvailable),
                BorrowedBooks = books.Count(b => !b.IsAvailable),
                TotalMembers = await _context.BorrowRecords13
                    .Select(br => br.BorrowerEmail)
                    .Distinct()
                    .CountAsync(),
                Books = books,
                UpcomingReturns = activeBorrows.Select(br => new UpcomingReturnViewModel
                {
                    BorrowRecordId = br.BorrowRecordId,
                    BookId = br.BookId,
                    BookTitle = br.Book.Title,
                    BorrowerName = br.BorrowerName,
                    BorrowDate = br.BorrowDate
                }).ToList(),
                RecentActivities = recentRecords.Select(br =>
                {
                    if (br.ReturnDate.HasValue)
                    {
                        return new ActivityItemViewModel
                        {
                            ActivityType = "return",
                            Message = $"'{br.Book.Title}' returned by {br.BorrowerName}",
                            Timestamp = br.ReturnDate.Value
                        };
                    }

                    return new ActivityItemViewModel
                    {
                        ActivityType = "borrow",
                        Message = $"'{br.Book.Title}' borrowed by {br.BorrowerName}",
                        Timestamp = br.BorrowDate
                    };
                }).ToList()
            };

            return View(dashboard);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("NotFound");
            }

            var book = await _context.Books13.FindAsync(id);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("NotFound");
            }

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View(new Book { PublishedDate = DateTime.Today, IsAvailable = true });
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,ISBN,PublishedDate")] Book book)
        {
            book.IsAvailable = true;

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully added the book: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while adding the book.";
                return View("Error");
            }
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("NotFound");
            }

            var book = await _context.Books13.FindAsync(id);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("NotFound");
            }

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Author,ISBN,PublishedDate,IsAvailable")] Book book)
        {
            if (id != book.BookId)
            {
                TempData["ErrorMessage"] = "Book ID mismatch.";
                return View("NotFound");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                var existingBook = await _context.Books13.AsNoTracking()
                    .FirstOrDefaultAsync(b => b.BookId == id);

                if (existingBook == null)
                {
                    TempData["ErrorMessage"] = $"No book found with ID {id}.";
                    return View("NotFound");
                }

                // Preserve protected fields: BookId and IsAvailable
                book.IsAvailable = existingBook.IsAvailable;

                _context.Update(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated the book: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await BookExists(book.BookId))
                {
                    TempData["ErrorMessage"] = $"No book found with ID {book.BookId}.";
                    return View("NotFound");
                }

                throw;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while updating the book.";
                return View("Error");
            }
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("NotFound");
            }

            var book = await _context.Books13.FindAsync(id);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("NotFound");
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books13.FindAsync(id);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("NotFound");
            }

            var hasActiveBorrow = await _context.BorrowRecords13
                .AnyAsync(br => br.BookId == id && br.ReturnDate == null);

            if (hasActiveBorrow)
            {
                TempData["ErrorMessage"] = $"Cannot delete '{book.Title}' because it is currently borrowed. Please return the book first.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            try
            {
                _context.Books13.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted the book: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the book.";
                return View("Error");
            }
        }

        private async Task<bool> BookExists(int id)
        {
            return await _context.Books13.AnyAsync(e => e.BookId == id);
        }
    }
}
