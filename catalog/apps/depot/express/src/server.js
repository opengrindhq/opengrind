// Serves the depot on PORT (8080 by default) and, unless the settings turn it off, runs the release job beside it.
const { createApp } = require('./app');

const app = createApp();
const { settings, releaseJob, log } = app.locals.depot;
const port = Number(process.env.PORT ?? 8080);

const server = app.listen(port, () => {
  log.info(`depot listening on port ${port}`);
  if (settings.releaseEnabled) releaseJob.start();
});

function shutDown() {
  releaseJob.stop();
  server.close(() => process.exit(0));
}

process.on('SIGINT', shutDown);
process.on('SIGTERM', shutDown);
