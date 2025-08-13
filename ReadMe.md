
# Book Management System

## Overview
This project is a **Book Management System** built using **ASP.NET Core 8.0** with **Web API** and **Razor Pages**.  
It demonstrates proficiency in authentication, authorization, CRUD operations, jQuery AJAX integration, and proper API handling.

### Key Features:
- User Authentication via JWT tokens
- Role-based Authorization (Admin / User / Anonymous)
- CRUD operations for books
- Razor Pages UI integrated with AJAX
- Pagination, search, and dynamic UI updates
- API versioning (v1)
- Error handling and request validation

---

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or later
- SQL Server LocalDB or SQLite
- Node.js (for package management if required)

---

## Steps to Run

### 1. **Clone the Repository**
   ```bash
   git clone <repository_url>
   cd BookManagementSystem
   ```

### 2. **Restore NuGet Packages**
   Run the following command to restore the required NuGet packages:
   ```bash
   dotnet restore
   ```

### 3. **Database Migration (if you want to use your own migration or face issues with the existing one)**

   **Automatic Migration (Recommended)**  
   If you’re running the application for the first time or don't need to change the schema, **migrations have already been committed**. You just need to **update the connection string** in the `appsettings.json` file (located in the project root). Once done, you can **run the application** without manually running migrations:
   ```bash
   dotnet run
   ```
   The database will be created automatically if it doesn't exist, and pending migrations will be applied.

---

   **If you face issues with old migrations or want to handle migrations manually**:
   
   1. **Delete the Migrations Folder**:  
      If there are errors with the old migration folder or you need to start fresh with migrations, delete the existing `Migrations` folder in the project.
      
   2. **Add a New Migration**:  
      Run the following command to create a new migration based on the current model:
      ```bash
      dotnet ef migrations add InitialCreate -p BookManager/BookManager.csproj -s BookManager/BookManager.csproj
      ```
      
   3. **Update the Database**:  
      Apply the new migration to the database with this command:
      ```bash
      dotnet ef database update -p BookManager/BookManager.csproj -s BookManager/BookManager.csproj
      ```

### 4. **Run the Application**

   Once the database migration is completed (either automatically or manually), run the application with the following command:
   ```bash
   dotnet run
   ```

   Open the app in a browser at: `https://localhost:5001` (HTTPS required).

---

### Test User Credentials
- **Admin User** (for full access):
  - Email: `admin@demo.com`
  - Password: `Admin@123`

- **Standard User** (can only manage their own books):
  - You can register a new user via the **Register** page.

#### User Roles:
- **Admin**: Full CRUD access to all books.
- **User**: Read all books, CRUD only for their own books.
- **Anonymous**: Read-only access.

---

## API Endpoints

### Books API (v1)

All API requests requiring authentication should include the **JWT token** in the `Authorization` header:
```bash
Authorization: Bearer <jwt_token>
```

| Endpoint              | Method | Description                                      | Auth Required |
|-----------------------|--------|--------------------------------------------------|---------------|
| `/api/books`          | GET    | Get all books (paginated)                       | No / Yes      |
| `/api/books/{id}`     | GET    | Get a book by ID                               | No / Yes      |
| `/api/books`          | POST   | Create a new book                              | Yes           |
| `/api/books/{id}`     | PUT    | Update book by ID (Admin / Owner only)         | Yes           |
| `/api/books/{id}`     | DELETE | Delete book by ID (Admin / Owner only)         | Yes           |
| `/api/books/search`   | GET    | Search books by title or author                | No            |

Example **AJAX Request** to get all books:
```javascript
$.ajax({
    url: '/api/books',
    method: 'GET',
    headers: {
        'Authorization': 'Bearer ' + localStorage.getItem('jwtToken')
    },
    data: { page: 1, pageSize: 10 },
    success: function(data) {
        console.log(data);
    }
});
```

Sample response:
```json
{
    "id": 1,
    "title": "C# in Depth",
    "author": "Jon Skeet",
    "isbn": "1234567890",
    "publishedDate": "2021-01-01T00:00:00",
    "price": 499.99,
    "genre": "Programming",
    "stock": 10,
    "createdBy": "admin@demo.com",
    "createdAt": "2025-08-13T12:00:00"
}
```

---

## Razor Pages

- **/Pages/Account/Login.cshtml** – Login page
- **/Pages/Account/Register.cshtml** – User registration page
- **/Pages/Account/Logout.cshtml** – Logout page
- **/Pages/Books/Index.cshtml** – Book listing with AJAX
- **/Pages/Books/Details.cshtml** – Book details page
- **/Pages/Books/Create.cshtml** – Create book form
- **/Pages/Books/Edit.cshtml** – Edit book form

---

### Assumptions Made:
- Admin credentials are predefined as shown above.
- Users must register to perform create/edit/delete operations for their own books.
- JWT token expiration is handled on the client-side (auto redirect on 401).
- All date/time values are in local server time (UTC conversion not implemented for simplicity).
- API versioning is done using `/api/v1/books` (v1 default).
- Pagination defaults to 10 records per page.
- Input validation is implemented using Data Annotations.

### Notes:
- Basic Bootstrap is used for styling.
- Proper error handling and logging are implemented.
- All AJAX requests include the JWT token for authenticated actions.
- Swagger is included for API documentation at `/swagger`.
