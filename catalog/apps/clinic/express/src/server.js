// Serves the clinic on PORT (8080 by default) and, unless the settings turn it off, runs the reminder job beside it.
const { createApp } = require('./app');

const app = createApp();
const { settings, reminders, log } = app.locals.clinic;
const port = Number(process.env.PORT ?? 8080);

const server = app.listen(port, () => {
  log.info(`clinic listening on port ${port}`);
  if (settings.remindersEnabled) reminders.start();
});

function shutDown() {
  reminders.stop();
  server.close(() => process.exit(0));
}

process.on('SIGINT', shutDown);
process.on('SIGTERM', shutDown);
