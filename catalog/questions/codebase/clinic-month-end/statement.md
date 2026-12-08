You've joined the team behind a small outpatient clinic's booking service. Doctors bill their visits, the front desk issues and voids invoices, patients pay them in the app, and the desk reads a revenue report at the end of each month. The README at the project's root describes the service, who may call what, every endpoint and the demo data every start begins with.

It's the first month the clinic closes its books in the service, and the bookkeeper found four problems:

- Dr Okafor voided one of her own invoices. Only the front desk may void.
- Patients pressing "Pay" in the app get an error every time.
- The revenue report for 1 to 4 March leaves out the invoices issued on the 4th.
- The report's patient-due total is the same number as what the insurers owe.

The month-end tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time.

Then patients want to see their bills. Add `GET /api/invoices/mine` for patients: the signed-in patient's invoices, newest first, each in the usual invoice shape, and an empty list for a patient with none. A doctor or the desk gets 403, and a call without a token 401. Add it to the README's API section too. The last of the month-end tests cover it.

Doctors bill their own visits and patients pay through the same API, and the tests do too. When you submit, more tests check the same rules on other invoices and other roles. The project has other rough edges that this ticket doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
