// A small logger: one line per event on the console, below a level the settings choose.

const LEVELS = { debug: 10, info: 20, warn: 30, error: 40, off: 99 };

function createLogger(level = 'info') {
  const threshold = LEVELS[level] ?? LEVELS.info;
  const write = (name, stream) => (message, ...details) => {
    if (LEVELS[name] >= threshold) stream(`${new Date().toISOString()} ${name.toUpperCase()} ${message}`, ...details);
  };
  return {
    debug: write('debug', console.log),
    info: write('info', console.log),
    warn: write('warn', console.warn),
    error: write('error', console.error),
  };
}

module.exports = { createLogger };
