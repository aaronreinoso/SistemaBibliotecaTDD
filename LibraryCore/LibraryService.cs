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

        public LibraryService()
        {
            _books = new List<Book>();
            _users = new List<User>();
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
    }
}