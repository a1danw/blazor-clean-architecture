
clean architecture and vertical slices:
features based driven but folder types for generic files/classes

 presentation (client) -> infrastructure (db)
	  |      | 
     application (implements most stuff)
	  |
       domain (Core) (shared folder)


Domain Layer  - 
. Core business logic and domain entities
. Independent of frameworks and UI
. Focus on business needs: Blog Articles and Comments

Application Layer -
. Bridge between UI and domain
. Coordination of application logic with domain layer
. CRUD operations for blog articles
. CQRS and services

Infrastructure Layer -
. Data persistence and external interfaces
. Implementing application and domain layer interfaces
. Example: Entity framework for database access

Presentation Layer (WebUI) - 
. Blazor interacts with application layer to present data and handle user inputs
