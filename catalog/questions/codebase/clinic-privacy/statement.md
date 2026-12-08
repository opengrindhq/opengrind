You've joined the team behind a small outpatient clinic's booking service. Patients, doctors and the front desk sign in with a bearer token, and the service decides who may read which records. The README at the project's root describes the service, its tokens, who may call what, every endpoint and the demo data every start begins with.

Before the clinic's audit, a security review found three holes:

- A patient decoded the part before the dot in their sign-in token, changed PATIENT to ADMIN, encoded it again and read the desk's reports with it.
- Ben Carter read Ana Silva's record, insurance included, by changing the patient id in the address.
- Dr Okafor's day list for 1 March showed every doctor's visits that day, not just hers.

The privacy tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time.

Then the desk needs to record a patient's insurance. Add `PUT /api/admin/patients/{id}/insurance` for the desk only, with a body such as `{"insurer": "Harbor Mutual", "coverPercent": 50}`. A null or blank insurer means the patient has none, and then the cover is 0 whatever was sent. The cover is a whole number from 0 to 100. It answers 200 with the patient, as `GET /api/patients/{id}` shows it, 400 for a bad cover and 404 with the usual error body for an unknown patient. Invoices already made keep their amounts; new ones use the new cover. Add it to the README's API section too. The last of the privacy tests cover it.

Patients still read their own record, doctors read any patient's, and every test signs in the usual way. When you submit, more tests check the same rules on other records and other roles. The project has other rough edges that this review doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
