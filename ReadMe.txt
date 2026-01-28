Galactic Delivery Race - Backend System

How to set up and build the solution

Prerequisites:
•	.NET 8 SDK installed

Steps:
# Clone or download the repository
# Navigate to the solution directory

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

How to run the application
# From the solution root directory
dotnet run --project SpaceDeliveryRace.ConsoleApp

What happens: The console app will automatically run three delivery scenarios, demonstrate concurrency control, and show fleet management capabilities.

How to run tests
# From the solution root directory
dotnet test

# Or with more details
dotnet test --verbosity normal

Assumptions:
1. Using in-memory storage instead of real database is fine for demo purpose.

Details of similar project (CMS):
I have worked on a similar project (Container Management System) with Kotahi Logistics where events were sent to us through webhook from a third party. 
The events were related to containers transported by Fonterra. 
We saved those events into db and Azure Data Lake (for reporting and checking accuracy).
We used Kafka to handle the processing, implemented a service to create milestones (events that are useful) and then created summaries and provided APIs.

2. Synchronous processing: Events are processed in-process. We can use Kafka to handle the event processing.
It would work as follows:

DeliveryService -> Event store -> Kafka Topic(events{event:"DeliveryStarted", deliveryid:"1230001", ..} -> multiple consumers (1. Event logger, notification service, etc)

3. Single process - Not designed for distributed deployment; production would need distributed coordination

4.	Demo data is sufficient - Using factory-generated test data instead of real data entry

5.	Console output is adequate - Production would use structured logging (Serilog, Application Insights)

6.	No authentication/authorization - Production would require proper security

For a system that will be productionsed, we need following:
- Identity provider like authentication service, client credentials and app registrations.
- API gateway, set up cors and JWT bearer authentication
- Audit trail
- Business rule enforcement with user context and autorization exceptions
- Authorize attributes on controllers, policy-based authorization on endpoints
- Input valiadtion, anti-forgery tokens
- Storing JWT secrets in Key Vault, secure connection strings

7.	Event store is append-only - No event deletion or compaction implemented

Key design decisions

1. Event Sourcing
•	All state changes are captured as domain events
•	Events are stored in an append-only log with sequence numbers
•	Current state is derived by replaying events from the event store
•	Provides complete audit trail and enables temporal queries


2. Optimistic Concurrency Control
•	Version-based locking instead of pessimistic locks
•	Each aggregate tracks a version number that increments with every event
•	Concurrent modifications detected via ConcurrencyException
•	Enables high concurrency without blocking


3. Domain-Driven Design
•	Delivery is the aggregate root with encapsulated business logic
•	Value objects (Checkpoint, Location) are immutable
•	Business rules enforced in the domain layer
•	No infrastructure concerns leak into domain


4. Clean Architecture (4 layers)
•	Domain: Core business logic, no dependencies
•	Application: Use cases, interfaces for repositories/handlers
•	Infrastructure: Concrete implementations (repositories, event dispatcher)
•	ConsoleApp: Entry point, orchestration


5. CQRS Pattern
•	Commands: CreateDelivery, StartDelivery, RecordIncident, etc.
•	Queries: GetAllDeliveries, GetByStatus, GetByDriver, etc.
•	Separates read and write concerns


6. In-Memory Implementation
•	Chose simplicity over persistence to focus on patterns
•	Easy to swap with SQL/NoSQL implementations (interface-based)
•	Thread-safe using ConcurrentDictionary and per-aggregate locks


7. Generic Repository Pattern
•	IRepository<T> base interface for master data (Driver, Vehicle, Route)
•	Reduces code duplication
•	Type-safe and consistent API


8. Event Handlers
•	DeliveryEventLogger: Logs all events
•	DeliveryMetricsHandler: Tracks real-time incident metrics
•	Demonstrates reactive architecture
•	Easy to add new handlers without modifying existing code
