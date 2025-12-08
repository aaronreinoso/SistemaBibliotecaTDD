// LibraryTests/LibraryServiceTests.cs
using Xunit;
using LibraryCore;
using System.Linq;

namespace LibraryTests
{
    public class LibraryServiceTests
    {
        [Fact]
        public void RegisterBook_ShouldAddBookToLibrary_WhenBookIsValid()
        {
            // Arrange (Preparar)
            var service = new LibraryService();
            var book = new Book("LIB001", "Metodologías Ágiles", "Autor X", 3);

            // Act (Actuar)
            service.RegisterBook(book);

            // Assert (Verificar)
            // Esperamos que la lista tenga 1 libro y que sea el que agregamos
            var storedBooks = service.GetAllBooks();
            Assert.Single(storedBooks); // Verifica que haya exactamente 1 elemento
            Assert.Equal("LIB001", storedBooks.First().Code);
        }

        [Fact]
        public void RegisterBook_ShouldNotAddBook_WhenCopiesAreZero()
        {
            // Arrange
            var service = new LibraryService();
            var book = new Book("LIB002", "Libro Sin Stock", "Autor Y", 0);

            // Act & Assert
            // Esperamos que lance una excepción si intentamos registrar con 0 copias
            var exception = Assert.Throws<ArgumentException>(() => service.RegisterBook(book));
            Assert.Equal("Copies must be greater than 0", exception.Message);
        }

        [Fact]
        public void RegisterBook_ShouldNotAddBook_WhenCodeAlreadyExists()
        {
            // Arrange
            var service = new LibraryService();
            var book1 = new Book("LIB001", "Libro 1", "Autor", 1);
            var book2 = new Book("LIB001", "Libro Duplicado", "Autor", 1); // Mismo código

            // Act
            service.RegisterBook(book1); // El primero entra bien

            // Assert
            // El segundo debe fallar
            var exception = Assert.Throws<InvalidOperationException>(() => service.RegisterBook(book2));
            Assert.Equal("Book code already exists", exception.Message);
        }

        // TEST 1: Registro Exitoso
        [Fact]
        public void RegisterUser_ShouldAddUser_WhenValid()
        {
            // Arrange
            var service = new LibraryService();
            var user = new User("USR001", "Juan Perez");

            // Act
            service.RegisterUser(user);

            // Assert
            var storedUsers = service.GetAllUsers();
            Assert.Single(storedUsers);
            Assert.Equal("Juan Perez", storedUsers.First().Name);
        }

        // TEST 2: Validación de Nombre Vacío
        [Fact]
        public void RegisterUser_ShouldThrow_WhenNameIsEmpty()
        {
            // Arrange
            var service = new LibraryService();
            var user = new User("USR002", ""); // Nombre vacío

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => service.RegisterUser(user));
            Assert.Equal("Name cannot be empty", exception.Message);
        }

        // TEST 3: Validación de Código Duplicado
        [Fact]
        public void RegisterUser_ShouldThrow_WhenCodeAlreadyExists()
        {
            // Arrange
            var service = new LibraryService();
            var user1 = new User("USR001", "Juan");
            var user2 = new User("USR001", "Pedro"); // Mismo código

            service.RegisterUser(user1);

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => service.RegisterUser(user2));
            Assert.Equal("User code already exists", exception.Message);
        }

        // TEST 1: Préstamo Exitoso (Verifica que baje el stock)
        [Fact]
        public void LoanBook_ShouldCreateLoanAndDecreaseCopies_WhenValid()
        {
            // Arrange
            var service = new LibraryService();
            var book = new Book("LIB001", "Libro TDD", "Autor A", 3); // 3 copias iniciales
            var user = new User("USR001", "Maria");

            service.RegisterBook(book);
            service.RegisterUser(user);

            // Act
            service.LoanBook("LIB001", "USR001");

            // Assert
            var loans = service.GetAllLoans();
            Assert.Single(loans); // Se creó el préstamo

            var storedBook = service.GetAllBooks().First(b => b.Code == "LIB001");
            Assert.Equal(2, storedBook.Copies); // ¡IMPORTANTE! El stock bajó de 3 a 2
        }

        // TEST 2: Fallo si el libro no existe
        [Fact]
        public void LoanBook_ShouldThrow_WhenBookNotFound()
        {
            var service = new LibraryService();
            var user = new User("USR001", "Maria");
            service.RegisterUser(user);

            var exception = Assert.Throws<KeyNotFoundException>(() => service.LoanBook("NO-EXISTE", "USR001"));
            Assert.Equal("Book not found", exception.Message);
        }

        // TEST 3: Fallo si el usuario no existe
        [Fact]
        public void LoanBook_ShouldThrow_WhenUserNotFound()
        {
            var service = new LibraryService();
            var book = new Book("LIB001", "Libro TDD", "Autor A", 3);
            service.RegisterBook(book);

            var exception = Assert.Throws<KeyNotFoundException>(() => service.LoanBook("LIB001", "NO-EXISTE"));
            Assert.Equal("User not found", exception.Message);
        }

        // TEST 4: Fallo si no hay stock (0 ejemplares)
        [Fact]
        public void LoanBook_ShouldThrow_WhenNoCopiesAvailable()
        {
            // Arrange
            var service = new LibraryService();
            var book = new Book("LIB001", "Libro Agotado", "Autor A", 1); // Solo 1 copia
            var user1 = new User("USR001", "Maria");
            var user2 = new User("USR002", "Juan");

            service.RegisterBook(book);
            service.RegisterUser(user1);
            service.RegisterUser(user2);

            // Act
            service.LoanBook("LIB001", "USR001"); // Se lleva la última copia (stock queda en 0)

            // Assert
            // Juan intenta llevarse el libro pero ya está en 0
            var exception = Assert.Throws<InvalidOperationException>(() => service.LoanBook("LIB001", "USR002"));
            Assert.Equal("No copies available", exception.Message);
        }

        // TEST 1: Devolución Exitosa
        [Fact]
        public void ReturnBook_ShouldCloseLoanAndIncreaseCopies_WhenLoanExists()
        {
            // Arrange
            var service = new LibraryService();
            var book = new Book("LIB001", "Libro TDD", "Autor A", 2); // 2 copias iniciales
            var user = new User("USR001", "Maria");

            service.RegisterBook(book);
            service.RegisterUser(user);
            service.LoanBook("LIB001", "USR001"); // Stock baja a 1

            // Act (Devolver el libro)
            service.ReturnBook("LIB001", "USR001");

            // Assert
            // 1. Verificar que el préstamo tiene fecha de devolución
            var loan = service.GetAllLoans().First();
            Assert.NotNull(loan.ReturnDate);

            // 2. Verificar que el stock subió de nuevo a 2
            var storedBook = service.GetAllBooks().First();
            Assert.Equal(2, storedBook.Copies);
        }

        // TEST 2: Fallo si no hay préstamo activo
        [Fact]
        public void ReturnBook_ShouldThrow_WhenNoActiveLoanFound()
        {
            // Arrange
            var service = new LibraryService();
            var book = new Book("LIB001", "Libro TDD", "Autor A", 5);
            var user = new User("USR001", "Maria");

            service.RegisterBook(book);
            service.RegisterUser(user);
            // ¡OJO! No hacemos el préstamo (LoanBook)

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() => service.ReturnBook("LIB001", "USR001"));
            Assert.Equal("No active loan found for this book and user", exception.Message);
        }
    }
}