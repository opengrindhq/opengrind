// The front desk's reports. Date ranges are clinic days, both ends included.
const { ApiError } = require('../errors');
const { AppointmentStatus, InvoiceStatus } = require('../models');
const { addDays, daysBetween } = require('../util/dates');
const formats = require('../util/formats');
const money = require('../util/money');

const MAX_RANGE_DAYS = 92;

class ReportService {
  constructor({ appointments, invoices, clinicTime }) {
    Object.assign(this, { appointments, invoices, clinicTime });
  }

  async daily(day) {
    const counts = await this.appointments.statusCounts(day, addDays(day, 1));
    return {
      date: formats.day(day),
      booked: counts[AppointmentStatus.BOOKED] ?? 0,
      completed: counts[AppointmentStatus.COMPLETED] ?? 0,
      noShows: counts[AppointmentStatus.NO_SHOW] ?? 0,
      cancelled: counts[AppointmentStatus.CANCELLED] ?? 0,
    };
  }

  /**
   * No-shows and late cancellations per doctor, for visits that were due in the range. Doctors with none are left
   * out; the most missed come first, then by name.
   */
  async missed(first, last) {
    checkRange(first, last);
    const perDoctor = new Map();
    for (const a of await this.appointments.missed(first, addDays(last, 1))) {
      if (!perDoctor.has(a.doctorId)) {
        perDoctor.set(a.doctorId, { doctorId: a.doctorId, doctorName: a.doctor.fullName, noShows: 0,
          lateCancellations: 0, missed: 0 });
      }
      const row = perDoctor.get(a.doctorId);
      row[a.status === AppointmentStatus.NO_SHOW ? 'noShows' : 'lateCancellations'] += 1;
      row.missed += 1;
    }
    const rows = [...perDoctor.values()].sort((a, b) => b.missed - a.missed ||
      (a.doctorName < b.doctorName ? -1 : a.doctorName > b.doctorName ? 1 : 0));
    return { from: formats.day(first), to: formats.day(last), doctors: rows };
  }

  /** What was billed on invoices issued in the range and not voided. */
  async revenue(first, last) {
    checkRange(first, last);
    const row = await this.invoices.revenue([InvoiceStatus.ISSUED, InvoiceStatus.PAID],
      this.clinicTime.startOfDay(first), this.clinicTime.startOfDay(addDays(last, 1)));
    return {
      from: formats.day(first),
      to: formats.day(last),
      invoices: row.invoices,
      subtotal: money.text(row.subtotal),
      discounts: money.text(row.discounts),
      insurance: money.text(row.insurance),
      patientDue: money.text(row.patientDue),
    };
  }
}

function checkRange(first, last) {
  if (last < first) throw ApiError.badRequest('to: must not be before from');
  if (daysBetween(first, last) >= MAX_RANGE_DAYS) {
    throw ApiError.badRequest(`to: a report covers at most ${MAX_RANGE_DAYS} days`);
  }
}

module.exports = { ReportService };
