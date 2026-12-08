You've joined the team that runs the booking service of a small outpatient clinic. Patients read their visits in the clinic's mobile app, a page at a time, through `GET /api/appointments/mine`. The README at the project's root describes the service, its rules and every endpoint, including how this list is ordered and paged, and lists the demo data every start begins with.

The mobile team reports three problems:

- A patient booked a visit for the 26th and then one for the 17th. The 26th is at the top of their list.
- The app shows how many visits a patient has from the list's `total`, and it shows the number of visits on the page instead.
- Asking for two visits a page still returns all of them.

Your ticket is to make the list behave the way the README says. The visit list tests show each problem as a failing test; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time. When you submit, more tests check the same rules on other cases.

The repository has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
