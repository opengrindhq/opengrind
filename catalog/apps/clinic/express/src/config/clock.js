// The one clock the application reads. It tells the time as a Date, which is a UTC instant: code that needs the
// clinic's local date or time goes through util/clinic-time.js.

const systemClock = Object.freeze({
  now: () => new Date(),
});

/** A clock that never moves, for demos and tests. */
function fixedClock(instant) {
  const at = instant instanceof Date ? instant : parseInstant(instant);
  return Object.freeze({ now: () => new Date(at.getTime()) });
}

/** `2027-03-15T13:00:00Z`, or with an offset, as a Date. */
function parseInstant(text) {
  if (!/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(:\d{2}(\.\d+)?)?(Z|[+-]\d{2}:\d{2})$/.test(text)) {
    throw new Error(`not an instant: ${text}`);
  }
  return new Date(text);
}

function clockFrom(settings) {
  return settings.clockFixedInstant ? fixedClock(settings.clockFixedInstant) : systemClock;
}

module.exports = { systemClock, fixedClock, parseInstant, clockFrom };
