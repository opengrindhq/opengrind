# Clinic booking service

The backend of a small outpatient clinic. Patients sign up, find a doctor and book a slot; the front desk and the
doctors close each visit as completed or missed, bill it, and read a few reports. A scheduled job reminds patients
a day before their visit.

Express 5 and plain JavaScript (CommonJS), nothing else: routers that return JSON, services that hold the rules,
repositories over an in-memory store, signed bearer tokens checked by a middleware, and request bodies checked by
hand. Every start begins from the same demo data (see [Seed data](#seed-data)).

## Running it

```
npm install
npm start      # serves on port 8080 (PORT changes it) and runs the reminder job beside it
npm test       # the test suite
```

Node 22.12 or later. The data lives in memory, so every start is the demo data again.

Settings live in `src/config/settings.js`. The ones you are most likely to touch, with the environment variable
that sets each, where there is one; `createApp(options)` takes any of them too:

| Setting | Default | Meaning |
|---|---|---|
| `zone` (`CLINIC_ZONE`) | `America/New_York` | The clinic's time zone. Every date and time in the API is local to it. |
| `clockFixedInstant` (`CLINIC_CLOCK_FIXED_INSTANT`) | empty | Freezes the clock at an instant, such as `2027-03-15T13:00:00Z`. Empty means the real clock. |
| `tokenSecret` (`CLINIC_TOKEN_SECRET`) | a dev value | The key tokens are signed with. Set your own outside development. |
| `tokenTtlMs` | 8 hours | How long a token lasts. |
| `bookingWindowDays` | `60` | How far ahead a patient may book. |
| `lateCancelHours` | `24` | A cancellation closer than this to the start is a late cancellation. |
| `noShowFee` | `40.00` | The fee billed when a no-show is charged. |
| `remindersEnabled` (`CLINIC_REMINDERS_ENABLED`) | on | Lets `npm start` run the reminder job. |
| `seed` (`CLINIC_SEED`) | on | Loads the demo data at start. |
| `passwordCost` | `16384` | scrypt's cost for password hashes. |

The HTTP-level tests make their app with `testClient()` from `test/support/clinic.js`: the clock is fixed at
**Monday 15 March 2027, 09:00 clinic time** (13:00 UTC), the reminder job is off, passwords hash at a low cost so
that a sign-up takes a millisecond, and each call makes a new app with its own store, so each test starts from the
seed data. Requests go to the app in memory with `light-my-request`; nothing listens on a port.

## Code layout

```
src/
  app.js          createApp(): wires everything together
  server.js       listens on a port, starts the reminder job
  config/         the settings, the clock
  security/       tokens, passwords, the authentication middleware, the access rules, the signed-in user
  routes/         HTTP endpoints, one router per area
  forms/          request bodies and their checks
  services/       the rules: booking, visits, billing, reports
  repositories/   the in-memory store and its reads and writes, one module per record
  models/         the records and their states
  errors.js       ApiError and the JSON error handler
  scheduler/      the reminder job
  util/           money, dates, time ranges, the clinic's clock
  seed/           the demo data
test/             the app's own tests; support/ makes a test app
```

## Conventions

- **Times.** Appointment times are the clinic's local wall-clock time, written `2027-03-16T10:30:00` with no zone.
  Timestamps of events (`issuedAt`, `paidAt`, `expiresAt`) are UTC instants such as `2027-03-01T15:00:00Z`.
  Dates are `2027-03-16`.
- **Money.** Amounts are strings with two decimals, such as `"36.00"`. A request may send a number or a string.
  Every computed amount is rounded **half up** to the cent.
- **Auth.** Send `Authorization: Bearer <token>` with the token from `POST /api/auth/login`. Roles are `PATIENT`,
  `DOCTOR` and `ADMIN` (the front desk).
- **Errors.** Every error is JSON `{"error": "<message>"}`:

| Status | When |
|---|---|
| 400 | The request is invalid. A validation error names the field: `{"error": "lines[0].quantity: must be greater than or equal to 1"}`. |
| 401 | No token, a bad one or an expired one: `{"error": "authentication required"}`; a failed login: `{"error": "invalid email or password"}`. |
| 403 | The role or the user may not do this: `{"error": "forbidden"}` from the security rules, or a reason from the service. |
| 404 | No such record (`{"error": "appointment 99 not found"}`) or endpoint. |
| 409 | The request clashes with the current state: a slot already taken, an appointment already closed, an invoice already made. |

## Booking rules

- A doctor works in weekly blocks (for example Monday 09:00-12:00). Each block is cut into slots of the doctor's
  slot length, from the block's start; a slot that would run past the block's end isn't offered.
- An appointment must start exactly at one of the doctor's slots, not in the past, and at most
  `bookingWindowDays` days ahead.
- Slots are half-open: a 10:00-10:30 visit and a 10:30-11:00 visit don't overlap. Cancelled visits take up no time.
- A doctor can't have two visits at the same time, and neither can a patient.
- A booked visit can be moved or cancelled until it starts. Cancelling less than
  `lateCancelHours` before the start is allowed and recorded as a late cancellation.
- Once a visit has started, its doctor or the desk closes it as completed or as a no-show. Only a booked visit can
  be closed.

## Billing rules

1. Each line's amount is quantity times unit price. The subtotal is the sum of the lines.
2. The discount is the discount percent (0 to 50) of the subtotal.
3. The insurer pays the patient's cover percent of what is left after the discount.
4. The patient owes the rest: subtotal - discount - insurance share.

Each step is rounded half up to the cent. A missed-appointment fee is billed in full to the patient: insurers don't
cover it.

## API

Roles: **anyone** needs no token; **signed in** is any role; otherwise the roles listed. "Own" means the patient
the record belongs to, or the doctor the appointment is with.

### Accounts

#### `POST /api/auth/register` (anyone)

Signs up a patient. Doctors and admins are created by the clinic.

```json
{"email": "sam@example.test", "password": "at-least-8", "fullName": "Sam Lee",
 "dateOfBirth": "1990-02-01", "phone": "+1 555 0100"}
```

`dateOfBirth` and `phone` are optional. `201` with the profile (below). `400` for a bad field; `409` if the email
is taken. Emails are stored in lower case.

#### `POST /api/auth/login` (anyone)

`{"email": "...", "password": "..."}` → `200`
`{"token": "...", "expiresAt": "2027-03-15T21:00:00Z", "userId": 7, "role": "PATIENT"}`; `401` if they don't match.

#### `GET /api/me` (signed in)

`200` `{"userId": 7, "email": "...", "fullName": "...", "role": "PATIENT", "patientId": 4, "doctorId": null}`.
`patientId` and `doctorId` are the ids the rest of the API uses.

### Doctors

#### `GET /api/doctors?specialty=` (anyone)

`200`, a list ordered by name, optionally only one specialty (case doesn't matter):

```json
[{"id": 1, "fullName": "Dr Maya Okafor", "specialty": "General practice", "room": "1", "slotMinutes": 30,
  "consultationFee": "80.00", "workingHours": [{"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"}]}]
```

#### `GET /api/doctors/{id}` (anyone)

`200`, one doctor as above; `404`.

#### `GET /api/doctors/{id}/slots?date=2027-03-16` (anyone)

`200` the doctor's free slots that day, earliest first: slots that haven't started and that no visit (other than a
cancelled one) takes up.

```json
{"doctorId": 1, "date": "2027-03-16",
 "slots": [{"startsAt": "2027-03-16T09:00:00", "endsAt": "2027-03-16T09:30:00"}]}
```

#### `GET /api/doctors/{id}/appointments?date=2027-03-16` (the doctor, ADMIN)

`200` every appointment of the doctor that day, cancelled ones included, in time order (appointment shape below).

#### `PUT /api/doctors/{id}/hours` (the doctor, ADMIN)

Replaces the weekly timetable: `{"blocks": [{"dayOfWeek": "MONDAY", "start": "09:00", "end": "12:00"}]}`. `200` the
doctor; `400` if a block ends before it starts or two blocks on a day overlap. Existing appointments are kept.

### Appointments

An appointment:

```json
{"id": 23, "doctorId": 1, "doctorName": "Dr Maya Okafor", "patientId": 7, "patientName": "Sam Lee",
 "startsAt": "2027-03-16T10:00:00", "endsAt": "2027-03-16T10:30:00", "status": "BOOKED",
 "reason": "Check-up", "note": null, "lateCancellation": false, "invoiceId": null}
```

`status` is `BOOKED`, `COMPLETED`, `NO_SHOW` or `CANCELLED`. `invoiceId` is the visit's invoice, if it has one.

#### `POST /api/appointments` (PATIENT, ADMIN)

`{"doctorId": 1, "startsAt": "2027-03-16T10:00:00", "reason": "Check-up"}`. A patient books for themselves; the
desk adds `"patientId"`. `201` the appointment. `400` if the time is in the past, too far ahead or not one of the
doctor's slots; `404` for an unknown doctor or patient; `409` if the doctor or the patient is busy then.

#### `GET /api/appointments/mine?page=1&size=10` (PATIENT)

The patient's appointments, all statuses, earliest first. Pages count from 1; `size` is 1 to 50 (default 10).
`200` `{"page": 1, "size": 10, "total": 12, "items": [appointment, ...]}`; `400` for a page below 1 or a size
out of range.

#### `GET /api/appointments/{id}` (own patient, own doctor, ADMIN)

`200` the appointment; `403`; `404`.

#### `POST /api/appointments/{id}/reschedule` (own patient, ADMIN)

`{"startsAt": "2027-03-16T11:00:00"}`. Moves a booked visit that hasn't started, under the booking rules. `200`;
`400`; `409` if it isn't booked, has started, or the new time is taken.

#### `POST /api/appointments/{id}/cancel` (own patient, ADMIN)

No body. `200` the appointment, `CANCELLED`, with `lateCancellation` set by the clinic's notice period; `409` if it
isn't booked or has started.

#### `POST /api/appointments/{id}/complete` (own doctor, ADMIN)

Optional body `{"note": "..."}`. `200`, `COMPLETED`; `409` if it hasn't started or isn't booked.

#### `POST /api/appointments/{id}/no-show` (own doctor, ADMIN)

Optional body `{"note": "Called twice", "chargeFee": true}`. Marks the visit `NO_SHOW` and keeps the note. With
`chargeFee`, also issues an invoice for `noShowFee`, with one line "Missed appointment fee", no discount and
no insurance share; its id is the response's `invoiceId`. `200`; `403` for a patient or another doctor; `409` if it
hasn't started or isn't booked.

### Patients

#### `GET /api/patients/{id}` (the patient, DOCTOR, ADMIN)

`200` `{"id": 1, "fullName": "Ana Silva", "email": "...", "dateOfBirth": "1988-04-12", "phone": null,
"insurer": "Bluefield Health", "insuranceCoverPercent": 80}`; `403`; `404`.

#### `GET /api/patients/{id}/attendance` (the patient, DOCTOR, ADMIN)

How the patient has kept their appointments: `200`
`{"patientId": 1, "completed": 2, "noShows": 0, "lateCancellations": 0, "upcoming": 1}`. `completed` and
`noShows` count visits with that status; `lateCancellations` counts cancelled visits that were cancelled late;
`upcoming` counts booked visits that haven't started yet. `403` for another patient; `404` for an unknown id.

#### `PUT /api/admin/patients/{id}/insurance` (ADMIN)

`{"insurer": "Harbor Mutual", "coverPercent": 50}`; a null insurer means none. `200` the patient. Existing invoices
keep the amounts they were made with.

### Invoices

An invoice:

```json
{"id": 4, "number": "INV-2027-00004", "appointmentId": 2, "patientId": 2, "status": "DRAFT",
 "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00", "amount": "80.00"}],
 "discountPercent": 0, "subtotal": "80.00", "discount": "0.00", "insuranceShare": "0.00",
 "patientDue": "80.00", "issuedAt": null, "paidAt": null}
```

#### `POST /api/invoices` (own doctor, ADMIN)

```json
{"appointmentId": 2, "discountPercent": 10,
 "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]}
```

Makes a `DRAFT` invoice for a completed visit, with the totals worked out by the billing rules and the patient's
current insurance. 1 to 20 lines; each needs a description (up to 120 characters), a quantity of 1 to 100 and a
unit price of 0 or more with at most two decimals. `discountPercent` is 0 to 50, default 0. `201` the invoice;
`400` for any invalid field, a line's included; `403`; `404`; `409` if the visit isn't completed or already has
an invoice.

#### `GET /api/invoices/{id}` (own patient, own doctor, ADMIN) and `GET /api/invoices/mine` (PATIENT)

`200` the invoice, or the patient's invoices, newest first.

#### `POST /api/invoices/{id}/issue` (ADMIN), `/pay` (own patient, ADMIN), `/void` (ADMIN)

`DRAFT` → `ISSUED` → `PAID`; a draft or issued invoice can be voided. `200` the invoice; `409` from any other status.

### Reports (ADMIN)

Ranges are clinic days with both ends included, at most 92 days; `400` if `to` is before `from`.

#### `GET /api/reports/daily?date=2027-03-08`

`200` `{"date": "2027-03-08", "booked": 0, "completed": 1, "noShows": 1, "cancelled": 0}`: the visits due that day,
by status.

#### `GET /api/reports/missed?from=2027-03-08&to=2027-03-14`

The visits due in the range that were missed (no-shows and late cancellations), per doctor. Doctors with none are
left out; the most missed first, then by name.

```json
{"from": "2027-03-08", "to": "2027-03-14",
 "doctors": [{"doctorId": 1, "doctorName": "Dr Maya Okafor", "noShows": 1, "lateCancellations": 1, "missed": 2}]}
```

#### `GET /api/reports/revenue?from=2027-03-01&to=2027-03-31`

Totals of the invoices issued in the range that are issued or paid (not drafts or void):
`{"from": ..., "to": ..., "invoices": 3, "subtotal": "202.50", "discounts": "8.25", "insurance": "101.13",
"patientDue": "93.12"}`.

### Admin

#### `POST /api/admin/reminders/run` (ADMIN)

Runs the reminder job now: `200` `{"sent": 2}`. The job reminds every booked visit starting within
`reminderLeadTimeMs` (24 hours) that hasn't had a reminder; moving a visit makes it due again.

## Seed data

Passwords: `admin-pass-1` for the admin, `doctor-pass-1` for every doctor, `patient-pass-1` for every patient.

| Doctor id | Name | Email | Specialty | Hours | Slot | Fee |
|---|---|---|---|---|---|---|
| 1 | Dr Maya Okafor | maya.okafor@clinic.test | General practice | Mon-Fri 09:00-12:00 | 30 min | 80.00 |
| 2 | Dr Tomas Lindqvist | tomas.lindqvist@clinic.test | Dermatology | Mon, Wed 13:00-17:00 | 30 min | 120.00 |
| 3 | Dr Priya Raman | priya.raman@clinic.test | Paediatrics | Tue, Thu 09:00-13:00 | 20 min | 90.00 |
| 4 | Dr Henrik Vale | henrik.vale@clinic.test | Physiotherapy | Mon-Thu 14:00-17:00 | 45 min | 70.00 |

| Patient id | Name | Email | Insurance |
|---|---|---|---|
| 1 | Ana Silva | ana.silva@clinic.test | Bluefield Health, 80% |
| 2 | Ben Carter | ben.carter@clinic.test | none |
| 3 | Chloe Nguyen | chloe.nguyen@clinic.test | Harbor Mutual, 50% |
| 4 | David Mensah | david.mensah@clinic.test | none |
| 5 | Elena Rossi | elena.rossi@clinic.test | Bluefield Health, 80% |
| 6 | Farid Haddad | farid.haddad@clinic.test | Harbor Mutual, 50% |

The admin is `admin@clinic.test` ("Front Desk").

| Appt | When (2027) | Doctor | Patient | Status |
|---|---|---|---|---|
| 1 | Mon 1 Mar 09:00 | Okafor | Ana | completed, invoice 1 (paid) |
| 2 | Mon 1 Mar 09:30 | Okafor | Ben | completed |
| 3 | Mon 1 Mar 13:00 | Lindqvist | Chloe | completed |
| 4 | Tue 2 Mar 09:00 | Raman | David | no-show, fee invoice 2 |
| 5 | Wed 3 Mar 10:00 | Okafor | Elena | cancelled late |
| 6 | Thu 4 Mar 14:00 | Vale | Farid | completed, invoice 3 |
| 7 | Mon 8 Mar 13:30 | Lindqvist | Ana | completed |
| 8 | Mon 8 Mar 10:00 | Okafor | Ben | no-show |
| 9 | Tue 9 Mar 14:45 | Vale | Chloe | no-show |
| 10 | Wed 10 Mar 09:00 | Okafor | David | cancelled late |
| 11 | Thu 11 Mar 09:20 | Raman | Elena | completed |
| 12 | Thu 11 Mar 11:00 | Okafor | Farid | cancelled |
| 13 | Fri 12 Mar 09:00 | Okafor | Ana | booked, not yet closed |
| 14 | Wed 10 Mar 14:00 | Lindqvist | Ben | booked, not yet closed |
| 15 | Fri 12 Mar 10:30 | Okafor | Chloe | cancelled |
| 16 | Mon 15 Mar 14:00 | Vale | David | booked |
| 17 | Mon 15 Mar 13:00 | Lindqvist | Farid | cancelled late |
| 18 | Tue 16 Mar 09:00 | Raman | Ana | booked |
| 19 | Wed 17 Mar 09:00 | Okafor | Chloe | booked |
| 20 | Mon 22 Mar 13:00 | Lindqvist | Elena | booked |
| 21 | Wed 24 Mar 11:30 | Okafor | Ben | booked |
| 22 | Mon 29 Mar 15:30 | Vale | Farid | booked |

## Known issues

Logged, not scheduled. Leave them alone unless a ticket asks for them.

- Signing in with capital letters in the email fails, although sign-up accepts them.
- Two invoices made at the same moment can get the same number; the second then fails with a 409.
- The reminder job reads every booked appointment on each run. Fine at our size; it won't be at ten times it.
- Token signatures are compared with an ordinary string comparison rather than a constant-time one.
