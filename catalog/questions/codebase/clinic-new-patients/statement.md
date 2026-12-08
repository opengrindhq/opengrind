You've joined the team behind a small outpatient clinic's booking service. New patients sign up in the clinic's mobile app, sign in, and look for a doctor. The README at the project's root describes the service, who may call what, every endpoint and the demo data every start begins with.

Support has four tickets about new patients:

- Someone signed up with `"role": "ADMIN"` in the request and got an admin account.
- The app's "session ends at" banner shows the wrong time, because `expiresAt` from the login doesn't look like the README's.
- A sign-up whose body was cut off in transit got a 500 instead of a 400.
- A patient typed a birth date in the future and was told to fix it. They fixed it and were then told the email is taken.

The new-patient tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time, and a token lasts eight hours.

The old version of the mobile app still sends `"role": "PATIENT"` with every sign-up, and it must keep working: every test signs up that way.

Then patients want to find a doctor by specialty. Make `GET /api/doctors` take `?specialty=`: only that specialty's doctors, whatever the case of the letters, still ordered by name, and an empty list when no doctor has it. A blank or missing filter lists everyone. Update the README's API section too. The last of the new-patient tests cover it.

When you submit, more tests check the same rules with other bodies and other accounts. The project has other rough edges that these tickets don't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
