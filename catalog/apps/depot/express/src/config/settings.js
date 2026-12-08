// The depot's settings. Each has a default here; the ones a deployment is likely to change can also come from the
// environment, and createApp() takes overrides (the tests use those), so nothing needs an edit here.

const HOUR = 60 * 60 * 1000;
const MINUTE = 60 * 1000;

const DEFAULTS = {
  // Empty means the real clock. Set it to an instant such as 2027-03-15T09:00:00Z to freeze time.
  clockFixedInstant: '',
  tokenSecret: 'change-me-before-going-live-7c41d9e0b2',
  tokenTtlMs: 8 * HOUR,
  // How long a new order holds its stock while the customer pays.
  reservationHoldMs: 30 * MINUTE,
  // Lets `npm start` run the job that releases holds that ran out, every releaseIntervalMs.
  releaseEnabled: true,
  releaseIntervalMs: MINUTE,
  shippingFeeCents: 495,
  // Orders whose goods come to at least this ship free.
  shippingFreeFromCents: 5000,
  // How long after shipping goods may be returned.
  returnWindowDays: 30,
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
    clockFixedInstant: env.DEPOT_CLOCK_FIXED_INSTANT,
    tokenSecret: env.DEPOT_TOKEN_SECRET,
    releaseEnabled: flag(env.DEPOT_RELEASE_ENABLED),
    seed: flag(env.DEPOT_SEED),
    logLevel: env.DEPOT_LOG_LEVEL,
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
