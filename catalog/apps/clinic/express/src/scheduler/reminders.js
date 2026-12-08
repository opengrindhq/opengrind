// Reminds patients of their visit a day ahead. "Sending" is a log line for now; the record of it (`reminderSentAt`)
// is what keeps a patient from getting two. server.js starts it on a timer, and the desk can run it at once through
// the API.
const { AppointmentStatus } = require('../models');
const { addMs } = require('../util/dates');
const formats = require('../util/formats');

class ReminderJob {
  constructor({ appointments, settings, clock, clinicTime, log }) {
    Object.assign(this, { appointments, settings, clock, clinicTime, log });
    this.timer = null;
  }

  /** Sends a reminder for every booked visit that starts within the lead time and has none yet; how many it sent. */
  async sendDueReminders() {
    const now = this.clinicTime.now();
    const horizon = addMs(now, this.settings.reminderLeadTimeMs);
    const sentAt = this.clock.now();
    const booked = await this.appointments.withStatus(AppointmentStatus.BOOKED);
    let sent = 0;
    for (const appointment of booked) {
      if (appointment.reminderSentAt !== null) continue;
      if (appointment.startsAt < now || appointment.startsAt > horizon) continue;
      this.log.info(`reminder: appointment ${appointment.id} with ${appointment.doctor.fullName} at ` +
        `${formats.localDateTime(appointment.startsAt)}`);
      appointment.markReminderSent(sentAt);
      await this.appointments.save(appointment);
      sent += 1;
    }
    return sent;
  }

  /** Runs the job every reminder interval until stop(). It doesn't keep the process alive by itself. */
  start() {
    if (this.timer) return;
    const round = async () => {
      try {
        const sent = await this.sendDueReminders();
        if (sent) this.log.info(`sent ${sent} appointment reminders`);
      } catch (error) {
        this.log.error('the reminder job failed', error);
      }
    };
    this.timer = setInterval(round, this.settings.reminderIntervalMs);
    this.timer.unref();
    round();
  }

  stop() {
    clearInterval(this.timer);
    this.timer = null;
  }
}

module.exports = { ReminderJob };
