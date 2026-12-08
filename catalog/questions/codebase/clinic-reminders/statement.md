You've joined the team that runs the booking service of a small outpatient clinic. A day before each visit the service reminds the patient. A timer runs the reminder job every 15 minutes, and the front desk can run it at once through `POST /api/admin/reminders/run`. The README at the project's root describes the service, its rules and every endpoint, and lists the demo data every start begins with.

Three problems reached the team this week:

- Patients get the same reminder again every quarter of an hour.
- A patient whose visit is at 09:00 tomorrow wasn't reminded when the desk ran the job at 09:00 today, although the README says the job reminds every visit within 24 hours.
- A patient found they could run the reminder job themselves, and that the desk's insurance page let them in too.

Your ticket is to make reminders behave the way the README says. The reminder tests show each problem as a failing test; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time. When you submit, more tests check the same rules on other cases.

The repository has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
