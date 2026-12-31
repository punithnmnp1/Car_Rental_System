# Car rental system

Two tools share the same six daily rates. The C# tool calculates a quote without storing customer details. The original C++ program manages bookings, invoices and cancellations.

## Quick quote in C#

With the .NET 10 SDK, run these commands from the repository root.

```sh
dotnet run --file Quote.cs -- --list
dotnet run --file Quote.cs -- 3 4
```

The second command selects a Ford for four days.

```json
{"model":"Ford","days":4,"dailyRate":175,"total":700}
```

Model IDs outside 1–6, fractional days and nonpositive days return exit code 2. The total uses 64-bit arithmetic. Prices use the original project's illustrative units.

## Booking console in C++

Open CarRental.cbp in Code::Blocks with a C++11 compiler or build from a terminal on Windows.

```sh
g++ -std=c++11 main.cpp -o rental.exe
.\rental.exe
```

Run beside the text assets. Use fictional details and a fresh output filename. The console displays vehicle information and writes plain-text rental records. It is a single-user demo. Keep records out of Git.

## Checks

- Model 1 for one day should cost 150. Model 6 for two days should cost 450.
- Enter letters, 0 and negative days in the console. Each should prompt again.
- Compare a modified invoice with the C# quote for the same model and duration.
