// LibraryClient/Program.cs
using LibraryCore;

// Instanciamos el servicio (nuestra "base de datos" en memoria)
var libraryService = new LibraryService();

// Agregamos unos datos de prueba iniciales para no empezar vacíos
libraryService.RegisterBook(new Book("LIB01", "Cien Años de Soledad", "Gabo", 3));
libraryService.RegisterBook(new Book("LIB02", "Clean Code", "Robert Martin", 2));
libraryService.RegisterUser(new User("USR01", "Estudiante 1"));

bool exit = false;

while (!exit)
{
    Console.Clear();
    Console.WriteLine("=== SISTEMA DE BIBLIOTECA TDD ===");
    Console.WriteLine("1. Registrar Libro");
    Console.WriteLine("2. Registrar Usuario");
    Console.WriteLine("3. Prestar Libro");
    Console.WriteLine("4. Devolver Libro");
    Console.WriteLine("5. Listar Todo (Libros y Préstamos)");
    Console.WriteLine("6. Salir");
    Console.Write("Seleccione una opción: ");

    var option = Console.ReadLine();

    try
    {
        switch (option)
        {
            case "1":
                RegisterBookUI(libraryService);
                break;
            case "2":
                RegisterUserUI(libraryService);
                break;
            case "3":
                LoanBookUI(libraryService);
                break;
            case "4":
                ReturnBookUI(libraryService);
                break;
            case "5":
                ListAllUI(libraryService);
                break;
            case "6":
                exit = true;
                break;
            default:
                Console.WriteLine("Opción inválida.");
                break;
        }
    }
    catch (Exception ex)
    {
        // Aquí capturamos las excepciones que lanzamos en LibraryCore (reglas de negocio)
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[ERROR]: {ex.Message}");
        Console.ResetColor();
    }

    if (!exit)
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}

// --- Métodos Auxiliares de la Interfaz ---

void RegisterBookUI(LibraryService service)
{
    Console.WriteLine("\n--- Registrar Libro ---");
    Console.Write("Código: ");
    string code = Console.ReadLine();
    Console.Write("Título: ");
    string title = Console.ReadLine();
    Console.Write("Autor: ");
    string author = Console.ReadLine();
    Console.Write("Ejemplares: ");
    int copies = int.Parse(Console.ReadLine());

    service.RegisterBook(new Book(code, title, author, copies));
    Console.WriteLine("¡Libro registrado con éxito!");
}

void RegisterUserUI(LibraryService service)
{
    Console.WriteLine("\n--- Registrar Usuario ---");
    Console.Write("Código: ");
    string code = Console.ReadLine();
    Console.Write("Nombre: ");
    string name = Console.ReadLine();

    service.RegisterUser(new User(code, name));
    Console.WriteLine("¡Usuario registrado con éxito!");
}

void LoanBookUI(LibraryService service)
{
    Console.WriteLine("\n--- Prestar Libro ---");
    Console.Write("Código del Libro: ");
    string bookCode = Console.ReadLine();
    Console.Write("Código del Usuario: ");
    string userCode = Console.ReadLine();

    service.LoanBook(bookCode, userCode);
    Console.WriteLine("¡Préstamo realizado exitosamente!");
}

void ReturnBookUI(LibraryService service)
{
    Console.WriteLine("\n--- Devolver Libro ---");
    Console.Write("Código del Libro: ");
    string bookCode = Console.ReadLine();
    Console.Write("Código del Usuario: ");
    string userCode = Console.ReadLine();

    service.ReturnBook(bookCode, userCode);
    Console.WriteLine("¡Libro devuelto exitosamente!");
}

void ListAllUI(LibraryService service)
{
    Console.WriteLine("\n--- LISTA DE LIBROS ---");
    var books = service.GetAllBooks();
    foreach (var b in books)
    {
        Console.WriteLine($"[{b.Code}] {b.Title} - Stock: {b.Copies}");
    }

    Console.WriteLine("\n--- LISTA DE PRÉSTAMOS ACTIVOS ---");
    var loans = service.GetAllLoans().Where(l => l.ReturnDate == null);
    if (!loans.Any()) Console.WriteLine("(No hay préstamos activos)");

    foreach (var l in loans)
    {
        Console.WriteLine($"Libro: {l.BookCode} prestado a Usuario: {l.UserCode} el {l.LoanDate}");
    }
}