You've joined the team behind a small outpatient clinic's booking service. When a patient doesn't turn up, their doctor or the front desk marks the visit as a no-show, can charge the clinic's missed-appointment fee, and the desk reads a weekly report of missed visits. The README at the project's root describes the service, who may call what, every endpoint and the demo data every start begins with.

QA tried the no-show flow before a release and filed this:

- A patient could mark their own visit as a no-show from the app.
- When Dr Okafor marked a no-show with a note and asked to charge the fee, the visit was marked, but the note was gone and no fee was billed.
- The desk could mark a visit that had been cancelled days earlier as a no-show.
- The missed-visits report for the week of 8 March shows more missed visits than happened that week.

The no-show tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time.

Then the doctors want to see how a patient has kept their appointments before a visit. Add `GET /api/patients/{id}/attendance`. It returns `{"patientId": 1, "completed": 2, "noShows": 0, "lateCancellations": 0, "upcoming": 1}`: the patient's completed visits, their no-shows, their cancellations that were late, and their booked visits that haven't started yet. Doctors, the front desk and the patient themselves may read it; another patient gets 403, and an unknown patient id gets 404 with the usual error body. Add it to the README's API section too. The last of the no-show tests cover it.

Patients book, move and cancel their own visits through the same API, and the tests do too. When you submit, more tests check the same rules on other visits and other roles. The project has other rough edges that this ticket doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
