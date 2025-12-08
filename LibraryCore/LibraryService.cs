// LibraryCore/LibraryService.cs
using System.Collections.Generic;
using System.Linq;

namespace LibraryCore
{
    public class LibraryService
    {
        // Una lista interna para guardar los libros (nuestra "base de datos" en memoria)
        private List<Book> _books;
        private List<User> _users;
        private List<Loan> _loans;

        public LibraryService()
        {
            _books = new List<Book>();
            _users = new List<User>();
            _loans = new List<Loan>();
        }

        public void RegisterBook(Book book)
        {
            // Regla 1: Ejemplares > 0
            if (book.Copies <= 0)
            {
                throw new ArgumentException("Copies must be greater than 0");
            }

            // Regla 2: No duplicados
            // Buscamos si ya existe algún libro con el mismo código
            if (_books.Any(b => b.Code == book.Code))
            {
                throw new InvalidOperationException("Book code already exists");
            }

            _books.Add(book);
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        // 2. Agrega estos métodos al final de la clase (vacíos para que falle el test)
        public void RegisterUser(User user)
        {
            // Regla 1: Nombre no puede estar vacío
            if (string.IsNullOrWhiteSpace(user.Name))
            {
                throw new ArgumentException("Name cannot be empty");
            }

            // Regla 2: No duplicados
            if (_users.Any(u => u.Code == user.Code))
            {
                throw new InvalidOperationException("User code already exists");
            }

            _users.Add(user);
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        public void LoanBook(string bookCode, string userCode)
        {
            // 1. Validar que el libro exista
            var book = _books.FirstOrDefault(b => b.Code == bookCode);
            if (book == null)
            {
                throw new KeyNotFoundException("Book not found");
            }

            // 2. Validar que el usuario exista
            var user = _users.FirstOrDefault(u => u.Code == userCode);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            // 3. Validar disponibilidad
            if (book.Copies <= 0)
            {
                throw new InvalidOperationException("No copies available");
            }

            // 4. Realizar el préstamo y disminuir stock
            book.Copies--; // Disminuimos stock

            var loan = new Loan(bookCode, userCode);
            _loans.Add(loan);
        }

        public List<Loan> GetAllLoans()
        {
            return _loans;
        }

        public void ReturnBook(string bookCode, string userCode)
        {
            // 1. Buscar un préstamo ACTIVO (que ReturnDate sea null)
            // Coincidiendo libro y usuario
            var loan = _loans.FirstOrDefault(l =>
                l.BookCode == bookCode &&
                l.UserCode == userCode &&
                l.ReturnDate == null);

            if (loan == null)
            {
                throw new InvalidOperationException("No active loan found for this book and user");
            }

            // 2. Cerrar el préstamo (poner fecha de devolución)
            loan.ReturnDate = DateTime.Now;

            // 3. Aumentar el stock del libro
            var book = _books.First(b => b.Code == bookCode); // Seguro existe si hubo préstamo
            book.Copies++;
        }
    }
}