# RepairDesk

Business system for phone & tech repair shops with: 
- Work orders
- Inventory 
- Bookings
- Costumer inquiries
in one place.


## Planned features
- **Work orders:** with status flow (Received -> Diagnosing -> Waiting for parts -> In repair -> Done -> Picked up)
- **Inventory:** for spare parts, with reservations and low-stock warnings
- **Customer & devices:** Model, IMEI, Condition at drop-off
- **Inquiries & quotes:** that turn into work orders
- **Customer portal** to trakc repair status by order number (maybe)

## Teck stack
- .NET 9 (ASP.NET core web API)
- xUnit, TDD
- Github Actions (CI)
- Planned: EF core + PostgreSQL, Angular, Docker

## Getting started

See [docs/domain.md](docs/domain.md) for the business rules and status flow.

```bash
git clone https://github.com/Jakob-johansson/RepairDesk.git
cd RepairDesk
dotnet build
dotnet test
```