// Doctors, their weekly hours, their free slots and their day's list.
const { ApiError } = require('../errors');
const { AppointmentStatus, dayName, dayNumber } = require('../models');
const { addDays, addMinutes, isoWeekday } = require('../util/dates');
const formats = require('../util/formats');
const money = require('../util/money');
const { TimeRange } = require('../util/time-range');

class DoctorService {
  constructor({ doctors, appointments, mapper, clinicTime }) {
    Object.assign(this, { doctors, appointments, mapper, clinicTime });
  }

  async list(specialty) {
    const wanted = specialty && specialty.trim() ? specialty.trim() : null;
    return (await this.doctors.search(wanted)).map(toResponse);
  }

  async get(doctorId) {
    return toResponse(await this.find(doctorId));
  }

  async replaceHours(actor, doctorId, data) {
    const doctor = await this.find(doctorId);
    requireSelfOrAdmin(actor, doctor);
    const blocks = data.blocks
      .map((b) => ({ dayOfWeek: dayNumber(b.dayOfWeek), startTime: b.start, endTime: b.end }))
      .sort((a, b) => a.dayOfWeek - b.dayOfWeek || a.startTime - b.startTime);
    blocks.forEach((block, i) => {
      if (block.endTime <= block.startTime) throw ApiError.badRequest('blocks: each block must end after it starts');
      const before = i > 0 ? blocks[i - 1] : null;
      if (before && before.dayOfWeek === block.dayOfWeek && before.endTime > block.startTime) {
        throw ApiError.badRequest(`blocks: two blocks on ${dayName(block.dayOfWeek)} overlap`);
      }
    });
    await this.doctors.replaceHours(doctor.id, blocks);
    return toResponse(await this.find(doctorId));
  }

  /**
   * The doctor's free slots on a day: every slot of their hours that day that hasn't started yet and that no
   * appointment (other than a cancelled one) takes up.
   */
  async freeSlots(doctorId, day) {
    const doctor = await this.find(doctorId);
    const now = this.clinicTime.now();
    const taken = (await this.appointments.doctorBetween(doctorId, day, addDays(day, 1)))
      .filter((a) => a.status !== AppointmentStatus.CANCELLED)
      .map((a) => new TimeRange(a.startsAt, a.endsAt));
    const free = (await this.slotsOf(doctor, day))
      .filter((slot) => slot.start >= now && !taken.some((t) => slot.overlaps(t)));
    return {
      doctorId,
      date: formats.day(day),
      slots: free.map((s) => ({ startsAt: formats.localDateTime(s.start), endsAt: formats.localDateTime(s.end) })),
    };
  }

  /** Every slot of the doctor's timetable on a day, taken or not. */
  async slotsOf(doctor, day) {
    const slots = [];
    for (const block of await this.doctors.hoursOn(doctor.id, isoWeekday(day))) {
      let start = addMinutes(day, block.startTime);
      const blockEnd = addMinutes(day, block.endTime);
      while (addMinutes(start, doctor.slotMinutes) <= blockEnd) {
        slots.push(TimeRange.of(start, doctor.slotMinutes));
        start = addMinutes(start, doctor.slotMinutes);
      }
    }
    return slots;
  }

  /** The doctor's appointments on a day, cancelled ones included, in time order. */
  async dayList(actor, doctorId, day) {
    const doctor = await this.find(doctorId);
    requireSelfOrAdmin(actor, doctor);
    return this.mapper.toResponses(await this.appointments.doctorBetween(doctorId, day, addDays(day, 1)));
  }

  async find(doctorId) {
    const doctor = await this.doctors.byId(doctorId);
    if (!doctor) throw ApiError.notFound('doctor', doctorId);
    return doctor;
  }
}

function requireSelfOrAdmin(actor, doctor) {
  if (!actor.isAdmin && !actor.isDoctor(doctor)) throw ApiError.forbidden('only this doctor or an admin can do this');
}

function toResponse(doctor) {
  return {
    id: doctor.id,
    fullName: doctor.fullName,
    specialty: doctor.specialty,
    room: doctor.room,
    slotMinutes: doctor.slotMinutes,
    consultationFee: money.text(doctor.consultationFee),
    workingHours: doctor.workingHours.map((h) => ({
      dayOfWeek: dayName(h.dayOfWeek), start: formats.clockTime(h.startTime), end: formats.clockTime(h.endTime),
    })),
  };
}

module.exports = { DoctorService };
