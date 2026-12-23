# ShoppingCartApp

A web-based shopping cart application developed using **ASP.NET Core MVC, C#, Entity Framework Core, and SQL Server**. The application allows users to browse electronic products, view product details, manage a shopping cart, and submit checkout information.

## Features

- Browse available electronic products.
- View product descriptions, prices, categories, and stock availability.
- Add products to the shopping cart.
- Increase or decrease product quantities.
- Remove products from the cart.
- View cart subtotal and total.
- View the cart item count in the navigation bar.
- Enter shipping and contact information through a checkout form.
- View an order success confirmation page.

## Technologies Used

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **Database:** Microsoft SQL Server (LocalDB)
- **ORM:** Entity Framework Core
- **Frontend:** HTML, CSS, Razor Views
- **UI Framework:** Bootstrap 5.3
- **Icons:** Bootstrap Icons
- **Development Environment:** Visual Studio / .NET CLI

## Database Models

- **Product:** Stores product name, description, price, image URL, category, and stock quantity.
- **CartItem:** Stores product ID, quantity, and session ID.
- **Order:** Defines checkout and customer information fields.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio or Visual Studio Code
- SQL Server LocalDB

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/Chanda12-svg/ShoppingCartApp.git
   ```

2. Open the project folder:

   ```bash
   cd ShoppingCartApp
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Apply database migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Open the local URL displayed in the terminal.

## Current Scope

The current implementation includes product browsing, session-based cart management, and a checkout form with a confirmation page. It does not currently implement payment processing or persistent order storage.

## Author

**Chanda Kumari Bhagat**

GitHub: [Chanda12-svg](https://github.com/Chanda12-svg)

---

*Developed as a learning project to practice ASP.NET Core MVC, database integration, and web application development.*
