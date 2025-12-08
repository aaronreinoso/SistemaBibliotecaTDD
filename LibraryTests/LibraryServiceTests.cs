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
    }
}