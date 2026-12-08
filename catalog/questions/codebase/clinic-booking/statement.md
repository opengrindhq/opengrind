You've joined the team that runs the booking service of a small outpatient clinic. Patients book visits with a doctor through it; the front desk and the doctors use the same API. The README at the project's root describes the service, its rules and every endpoint, and lists the demo data every start begins with.

The front desk has passed on three complaints from patients this week:

- "I picked the 10:30 slot that the app showed as free and it said the time was already taken. The 10:00 before it was booked, but mine starts when that one ends."
- "It's nine in the morning and I tried to book 11:00 today. The app said I can't book a time in the past."
- "The first page of my appointments starts with my third visit. The two before it are missing."

Your ticket is to make booking behave the way the README says. The booking tests show the complaints as failing tests; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time. When you submit, more tests check the same rules on other cases.

The project has other rough edges that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
