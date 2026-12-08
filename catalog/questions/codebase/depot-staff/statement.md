You've joined the team that runs the warehouse and order service of a small online shop. Customers sign themselves up; staff accounts are made by an admin. The README at the project's root describes the service, its settings, how signing in works, every endpoint and the demo data every start begins with.

Three problems came in:

- "Pickers are signed out eight minutes into their shift. The login answer says the token expires at 09:08."
- "Our app shows the sign-in screen whenever the API answers 401. When a token has run out, or there is none, the API answers 403 instead, so people land on an error page and stay stuck there."
- "Kim signed up as Kim.Lowe@Mail.test and can't sign in with the address she signed up with. When she tried again in lower case, the shop let her make a second account."

The sign-in tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC. Every test signs in the usual way, so a change that stops tokens working turns them all red.

Then admins need to add staff. Add `POST /api/admin/users` for admins only, with a body such as `{"email": "ravi.shah@depot.test", "password": "picker-pass-2", "fullName": "Ravi Shah", "role": "PICKER"}`. The role is `PICKER`, `MANAGER` or `ADMIN`. It answers 201 with the profile, as `GET /api/me` shows it; 400 for a bad field or the role `CUSTOMER`; 409 if the email is taken. The password follows the sign-up rules, and the new account can sign in at once. Add it to the README's API section too. The last tests in the sign-in tests cover it.

When you submit, more tests check the same rules on other accounts and tokens. The project has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
