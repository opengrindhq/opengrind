// The one clock the application reads. It tells the time as a Date, which is a UTC instant: the depot works in UTC
// throughout, every timestamp in the API is a UTC instant and every report day is a UTC day.

const systemClock = Object.freeze({
  now: () => new Date(),
});

/** A clock that never moves, for demos and tests. */
function fixedClock(instant) {
  const at = instant instanceof Date ? instant : parseInstant(instant);
  return Object.freeze({ now: () => new Date(at.getTime()) });
}

/** `2027-03-15T09:00:00Z`, or with an offset, as a Date. */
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
