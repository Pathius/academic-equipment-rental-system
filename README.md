# Academic Equipment Rental System

A CLI application written in C# dedicated to managing university devices. Supports registering new devices and users, renting and returning equipment, tracking overdue rentals, generating reports and saving/loading data to JSON.

## How to open the application

```bash
dotnet run --project APBD-Cw1-S29965
```

The application starts with seeded data from `Data/DataSeeder.cs` (devices and users) and presents an interactive menu.

## Design decisions

### Layer separation

The project is splitted into three layers: 
- **Models** - hold data and have no dependencies on services or UI
- **Services** - operate on models through interfaces
- **UI** - only calls services and formats output - it never contains business logic

### Cohesion

Each class has individual, designed responsility:
- `DeviceService` managing the Device collections
- `RentalService` managing the rentals
- `RentalPenaltyCalculator` managing the rental penalty calculation
- `ConsoleUI` managing the printed output to the CLI app user
- `Menu` managing the operations inside CLI (by selecting proper options)

### Coupling

- Services works with **interfaces**, not concrete implementations.
- `RentalService` receives `IDeviceService` through constructor injection - it uses `SetStatus` to mark devices as rented/available instead of modifying device properties directly.
- `ConsoleUI` depends only on model classes (`RentalReport`, `RentalReturnResult`), not on services.

### Inheritance

Inheritance is used twice in this project:
- `Device` is used for `Laptop`, `Camera`, `Projector`
- `User` is used for `Student`, `Employee`

### Penalty calculation

Late return penalties are calculated by `RentalPenaltyCalculator`, a dedicated static class.
It checks the user type (`Student` vs `Employee`) and applies different rates.
The rates are defined as constants at the top of the class, making them easy to find and modify.
`RentalService.ReturnDevice` calls the calculator and wraps the result in a `RentalReturnResult` object, which the UI layer then displays.

### JSON persistence

Saving and loading data into/from uses the **DTO pattern**.
Models contain object references, which would cause duplication and broken references if serialized directly.
Instead, `JsonDataHandler` converts models to flat DTOs on save and changes object references by matching IDs on load.

### Demo scenario

`DemoScenario` creates its own local instances of all services, completely isolated from the main application data.
This means running the demo does not affect any data the user has added through the menu.
After the demo finishes, its local services go out of scope and the data is discarded.

