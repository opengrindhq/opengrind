// The clinic's wall clock. Appointments are stored and shown in the clinic's local time; timestamps (created,
// cancelled, paid) are UTC instants. Both are Dates (see util/dates.js), so the names say which is which.

class ClinicTime {
  constructor(clock, zone) {
    this.clock = clock;
    this.zone = zone;
    this.parts = new Intl.DateTimeFormat('en-US', {
      timeZone: zone, hourCycle: 'h23', year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit',
      minute: '2-digit', second: '2-digit',
    });
  }

  /** The clinic's local time now. */
  now() {
    return this.toLocal(this.clock.now());
  }

  /** The clinic's local date today. */
  today() {
    const now = this.now();
    return new Date(Date.UTC(now.getUTCFullYear(), now.getUTCMonth(), now.getUTCDate()));
  }

  /** The wall-clock time in the clinic at an instant. */
  toLocal(instant) {
    const fields = Object.fromEntries(this.parts.formatToParts(instant).map((p) => [p.type, Number(p.value)]));
    return new Date(Date.UTC(fields.year, fields.month - 1, fields.day, fields.hour, fields.minute, fields.second,
      instant.getUTCMilliseconds()));
  }

  /** The instant of a wall-clock time in the clinic. In the hour a change of clocks skips, the time after it. */
  toInstant(local) {
    let instant = new Date(local.getTime() - this.offsetAt(local));
    instant = new Date(local.getTime() - this.offsetAt(instant));
    return instant;
  }

  /** The first instant of a local day in the clinic. */
  startOfDay(day) {
    return this.toInstant(day);
  }

  offsetAt(instant) {
    return this.toLocal(instant).getTime() - instant.getTime();
  }
}

module.exports = { ClinicTime };
