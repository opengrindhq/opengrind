const DayOfWeek = Object.freeze(['MONDAY', 'TUESDAY', 'WEDNESDAY', 'THURSDAY', 'FRIDAY', 'SATURDAY', 'SUNDAY']);

/** 1 for MONDAY to 7 for SUNDAY. */
function dayNumber(name) {
  return DayOfWeek.indexOf(name) + 1;
}

function dayName(number) {
  return DayOfWeek[number - 1];
}

class Doctor {
  constructor({ id = null, userId, fullName = null, specialty, room = null, slotMinutes, consultationFee,
    workingHours = [] }) {
    // fullName is the user's, read with the doctor; slotMinutes is the length of every appointment with this
    // doctor; consultationFee is in cents.
    Object.assign(this, { id, userId, fullName, specialty, room, slotMinutes, consultationFee, workingHours });
  }
}

/** One block of a doctor's weekly timetable, such as Monday 09:00-12:00. Times are minutes after midnight. */
class WorkingHours {
  constructor({ id = null, doctorId, dayOfWeek, startTime, endTime }) {
    Object.assign(this, { id, doctorId, dayOfWeek, startTime, endTime });
  }
}

module.exports = { DayOfWeek, dayNumber, dayName, Doctor, WorkingHours };
