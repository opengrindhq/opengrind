// The API's view of an appointment.
const formats = require('../util/formats');

class AppointmentMapper {
  constructor({ invoices }) {
    this.invoices = invoices;
  }

  async toResponse(a) {
    return {
      id: a.id,
      doctorId: a.doctorId,
      doctorName: a.doctor.fullName,
      patientId: a.patientId,
      patientName: a.patient.fullName,
      startsAt: formats.localDateTime(a.startsAt),
      endsAt: formats.localDateTime(a.endsAt),
      status: a.status,
      reason: a.reason,
      note: a.note,
      lateCancellation: a.lateCancellation,
      invoiceId: await this.invoices.idForAppointment(a.id),
    };
  }

  async toResponses(appointments) {
    return Promise.all(appointments.map((a) => this.toResponse(a)));
  }
}

module.exports = { AppointmentMapper };
