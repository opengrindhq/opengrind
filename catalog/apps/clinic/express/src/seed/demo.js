// Fixed demo data for March 2027: an admin, four doctors, six patients, a month of visits and three invoices. The
// README lists it. The ids are stable because the store starts empty and rows are inserted in this order.
//
// It writes the store's tables directly and at once, so the app has its data before it answers a request.
const { dayNumber } = require('../models');
const { hashPasswordSync } = require('../security/passwords');
const { addMinutes, parseClockTime, parseDate, parseLocalDateTime } = require('../util/dates');
const money = require('../util/money');

const CREATED = new Date('2027-02-20T15:00:00Z');

/** An instant written `2027-03-01T15:00`, in UTC. */
function utc(text) {
  return new Date(`${text}:00Z`);
}

function loadDemo(store, { passwordCost }) {
  if (store.users.count() > 0) return;

  const adminHash = hashPasswordSync('admin-pass-1', passwordCost);
  const doctorHash = hashPasswordSync('doctor-pass-1', passwordCost);
  const patientHash = hashPasswordSync('patient-pass-1', passwordCost);

  store.users.insert({ email: 'admin@clinic.test', passwordHash: adminHash, fullName: 'Front Desk', role: 'ADMIN',
    createdAt: CREATED });

  function doctor(email, fullName, specialty, room, slotMinutes, fee, start, end, days) {
    const user = store.users.insert({ email, passwordHash: doctorHash, fullName, role: 'DOCTOR', createdAt: CREATED });
    const made = store.doctors.insert({ userId: user.id, specialty, room, slotMinutes, consultationFee: money.of(fee) });
    for (const day of days) {
      store.workingHours.insert({ doctorId: made.id, dayOfWeek: dayNumber(day), startTime: parseClockTime(start),
        endTime: parseClockTime(end) });
    }
    return made;
  }

  function patient(email, fullName, born, insurer, cover) {
    const user = store.users.insert({ email, passwordHash: patientHash, fullName, role: 'PATIENT',
      createdAt: CREATED });
    return store.patients.insert({ userId: user.id, dateOfBirth: parseDate(born), phone: null,
      insurer, insuranceCoverPercent: insurer ? cover : 0 });
  }

  const WEEKDAYS = ['MONDAY', 'TUESDAY', 'WEDNESDAY', 'THURSDAY', 'FRIDAY'];
  const okafor = doctor('maya.okafor@clinic.test', 'Dr Maya Okafor', 'General practice', '1', 30, '80.00',
    '09:00', '12:00', WEEKDAYS);
  const lindqvist = doctor('tomas.lindqvist@clinic.test', 'Dr Tomas Lindqvist', 'Dermatology', '2', 30, '120.00',
    '13:00', '17:00', ['MONDAY', 'WEDNESDAY']);
  const raman = doctor('priya.raman@clinic.test', 'Dr Priya Raman', 'Paediatrics', '3', 20, '90.00',
    '09:00', '13:00', ['TUESDAY', 'THURSDAY']);
  const vale = doctor('henrik.vale@clinic.test', 'Dr Henrik Vale', 'Physiotherapy', '4', 45, '70.00',
    '14:00', '17:00', ['MONDAY', 'TUESDAY', 'WEDNESDAY', 'THURSDAY']);

  const ana = patient('ana.silva@clinic.test', 'Ana Silva', '1988-04-12', 'Bluefield Health', 80);
  const ben = patient('ben.carter@clinic.test', 'Ben Carter', '1975-11-02', null, 0);
  const chloe = patient('chloe.nguyen@clinic.test', 'Chloe Nguyen', '1992-07-23', 'Harbor Mutual', 50);
  const david = patient('david.mensah@clinic.test', 'David Mensah', '1969-01-30', null, 0);
  const elena = patient('elena.rossi@clinic.test', 'Elena Rossi', '2001-09-14', 'Bluefield Health', 80);
  const farid = patient('farid.haddad@clinic.test', 'Farid Haddad', '1983-05-05', 'Harbor Mutual', 50);

  function visit(doctor_, patient_, start, reason, { status = 'BOOKED', note = null, cancelledAt = null,
    late = false } = {}) {
    const startsAt = parseLocalDateTime(start);
    return store.appointments.insert({
      doctorId: doctor_.id, patientId: patient_.id, startsAt, endsAt: addMinutes(startsAt, doctor_.slotMinutes),
      status, reason, note, lateCancellation: late, cancelledAt: cancelledAt ? utc(cancelledAt) : null,
      reminderSentAt: null, createdAt: CREATED,
    });
  }

  // 1-6: the first week of March.
  const a1 = visit(okafor, ana, '2027-03-01T09:00', 'Persistent cough',
    { status: 'COMPLETED', note: 'Prescribed rest and fluids' });
  visit(okafor, ben, '2027-03-01T09:30', 'Blood pressure check', { status: 'COMPLETED' });
  visit(lindqvist, chloe, '2027-03-01T13:00', 'Rash on forearm', { status: 'COMPLETED' });
  const a4 = visit(raman, david, '2027-03-02T09:00', 'Child\'s vaccination',
    { status: 'NO_SHOW', note: 'No answer on the phone' });
  visit(okafor, elena, '2027-03-03T10:00', 'Sore throat',
    { status: 'CANCELLED', cancelledAt: '2027-03-02T23:00', late: true });
  const a6 = visit(vale, farid, '2027-03-04T14:00', 'Knee rehabilitation', { status: 'COMPLETED' });
  // 7-15: the second week.
  visit(lindqvist, ana, '2027-03-08T13:30', 'Mole check', { status: 'COMPLETED' });
  visit(okafor, ben, '2027-03-08T10:00', 'Follow-up', { status: 'NO_SHOW' });
  visit(vale, chloe, '2027-03-09T14:45', 'Back pain', { status: 'NO_SHOW' });
  visit(okafor, david, '2027-03-10T09:00', 'Headaches',
    { status: 'CANCELLED', cancelledAt: '2027-03-09T20:00', late: true });
  visit(raman, elena, '2027-03-11T09:20', 'Allergy review', { status: 'COMPLETED' });
  visit(okafor, farid, '2027-03-11T11:00', 'Flu jab', { status: 'CANCELLED', cancelledAt: '2027-03-05T16:00' });
  visit(okafor, ana, '2027-03-12T09:00', 'Test results');
  visit(lindqvist, ben, '2027-03-10T14:00', 'Skin check');
  visit(okafor, chloe, '2027-03-12T10:30', 'Prescription renewal',
    { status: 'CANCELLED', cancelledAt: '2027-03-08T14:00' });
  // 16-22: today (Monday 15 March) and later.
  visit(vale, david, '2027-03-15T14:00', 'Shoulder mobility');
  visit(lindqvist, farid, '2027-03-15T13:00', 'Eczema',
    { status: 'CANCELLED', cancelledAt: '2027-03-15T00:30', late: true });
  visit(raman, ana, '2027-03-16T09:00', 'Child\'s check-up');
  visit(okafor, chloe, '2027-03-17T09:00', 'Annual check');
  visit(lindqvist, elena, '2027-03-22T13:00', 'Acne follow-up');
  visit(okafor, ben, '2027-03-24T11:30', 'Blood test results');
  visit(vale, farid, '2027-03-29T15:30', 'Knee rehabilitation');

  function invoice(number, appointment, created, discountPercent, lines, totals, status, { issued = null,
    paid = null } = {}) {
    const [subtotal, discount, insurance, due] = totals.map(money.of);
    const made = store.invoices.insert({
      number, appointmentId: appointment.id, patientId: appointment.patientId, status, discountPercent, subtotal,
      discount, insuranceShare: insurance, patientDue: due, createdAt: utc(created),
      issuedAt: issued ? utc(issued) : null, paidAt: paid ? utc(paid) : null,
    });
    for (const [description, quantity, unitPrice] of lines) {
      const price = money.of(unitPrice);
      store.invoiceLines.insert({ invoiceId: made.id, description, quantity, unitPrice: price,
        amount: price * quantity });
    }
  }

  invoice('INV-2027-00001', a1, '2027-03-01T15:00', 0, [['Consultation', 1, '80.00']],
    ['80.00', '0.00', '64.00', '16.00'], 'PAID', { issued: '2027-03-01T15:00', paid: '2027-03-03T18:20' });
  invoice('INV-2027-00002', a4, '2027-03-02T17:00', 0, [['Missed appointment fee', 1, '40.00']],
    ['40.00', '0.00', '0.00', '40.00'], 'ISSUED', { issued: '2027-03-02T17:00' });
  invoice('INV-2027-00003', a6, '2027-03-04T21:00', 10, [['Consultation', 1, '70.00'], ['Exercise band', 1, '12.50']],
    ['82.50', '8.25', '37.13', '37.12'], 'ISSUED', { issued: '2027-03-04T21:00' });
}

module.exports = { loadDemo };
