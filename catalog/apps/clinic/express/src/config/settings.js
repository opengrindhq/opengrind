// The clinic's settings. Each has a default here; the ones a deployment is likely to change can also come from the
// environment, and createApp() takes overrides (the tests use those), so nothing needs an edit here.

const HOUR = 60 * 60 * 1000;
const MINUTE = 60 * 1000;

const DEFAULTS = {
  // The clinic's own time zone: every date and time in the API is local to it.
  zone: 'America/New_York',
  // Empty means the real clock. Set it to an instant such as 2027-03-15T13:00:00Z to freeze time.
  clockFixedInstant: '',
  tokenSecret: 'change-me-in-production-0f6d1c2b9a',
  tokenTtlMs: 8 * HOUR,
  bookingWindowDays: 60,
  lateCancelHours: 24,
  noShowFee: '40.00',
  remindersEnabled: true,
  reminderLeadTimeMs: 24 * HOUR,
  reminderIntervalMs: 15 * MINUTE,
  // Loads the demo data into the empty store at start.
  seed: true,
  // scrypt's cost for password hashes (a power of two). The tests lower it so that a sign-up takes a millisecond.
  passwordCost: 16384,
  logLevel: 'info',
};

function flag(text) {
  return text === undefined ? undefined : text === '1' || text.toLowerCase() === 'true';
}

function fromEnvironment(env) {
  return {
    zone: env.CLINIC_ZONE,
    clockFixedInstant: env.CLINIC_CLOCK_FIXED_INSTANT,
    tokenSecret: env.CLINIC_TOKEN_SECRET,
    remindersEnabled: flag(env.CLINIC_REMINDERS_ENABLED),
    seed: flag(env.CLINIC_SEED),
    logLevel: env.CLINIC_LOG_LEVEL,
  };
}

function withoutUndefined(values) {
  return Object.fromEntries(Object.entries(values).filter(([, value]) => value !== undefined));
}

/** The defaults, then the environment, then `overrides`; frozen. */
function loadSettings(overrides = {}, env = process.env) {
  const settings = { ...DEFAULTS, ...withoutUndefined(fromEnvironment(env)), ...withoutUndefined(overrides) };
  settings.clockFixedInstant = String(settings.clockFixedInstant ?? '').trim();
  return Object.freeze(settings);
}

module.exports = { loadSettings, DEFAULTS };
