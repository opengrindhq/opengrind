// Builds the clinic's Express app: the settings and the clock, the store and its repositories, the services, and the
// routes behind the authentication and the access rules. Every call makes a new app with its own store, so the tests
// each start from the demo data.
const express = require('express');
const { clockFrom } = require('./config/clock');
const { loadSettings } = require('./config/settings');
const { errorHandler, notFound } = require('./errors');
const { createRepositories } = require('./repositories');
const { adminRoutes } = require('./routes/admin');
const { appointmentRoutes } = require('./routes/appointments');
const { authRoutes } = require('./routes/auth');
const { doctorRoutes } = require('./routes/doctors');
const { invoiceRoutes } = require('./routes/invoices');
const { patientRoutes } = require('./routes/patients');
const { reportRoutes } = require('./routes/reports');
const { ReminderJob } = require('./scheduler/reminders');
const { accessRules } = require('./security/access');
const { authenticate } = require('./security/authenticate');
const { attachCurrentUser } = require('./security/current-user');
const { TokenService } = require('./security/tokens');
const { loadDemo } = require('./seed/demo');
const { AppointmentMapper } = require('./services/appointment-mapper');
const { AppointmentService } = require('./services/appointments');
const { AuthService } = require('./services/auth');
const { DoctorService } = require('./services/doctors');
const { InvoiceService } = require('./services/invoices');
const { PatientService } = require('./services/patients');
const { ReportService } = require('./services/reports');
const { VisitOutcomeService } = require('./services/visit-outcomes');
const { ClinicTime } = require('./util/clinic-time');
const { createLogger } = require('./util/log');

/** Everything the app is made of, wired together. `options` override the settings; `clock` replaces the clock. */
function createClinic(options = {}) {
  const { clock: givenClock, ...overrides } = options;
  const settings = loadSettings(overrides);
  const clock = givenClock ?? clockFrom(settings);
  const clinicTime = new ClinicTime(clock, settings.zone);
  const log = createLogger(settings.logLevel);
  const repositories = createRepositories();
  if (settings.seed) loadDemo(repositories.store, settings);

  const { users, doctors, patients, appointments, invoices } = repositories;
  const tokens = new TokenService(settings.tokenSecret, settings.tokenTtlMs, clock);
  const mapper = new AppointmentMapper({ invoices });
  const doctorService = new DoctorService({ doctors, appointments, mapper, clinicTime });
  const appointmentService = new AppointmentService({
    appointments, patients, doctorService, mapper, settings, clock, clinicTime,
  });
  const invoiceService = new InvoiceService({ invoices, appointments, settings, clock, clinicTime });
  const visitOutcomes = new VisitOutcomeService({ appointments, appointmentService, invoiceService, mapper, clinicTime });
  return {
    settings, clock, clinicTime, log, repositories, tokens,
    authService: new AuthService({ users, patients, doctors, tokens, clock, settings }),
    doctorService,
    appointmentService,
    visitOutcomes,
    invoiceService,
    patientService: new PatientService({ patients, appointments, clinicTime }),
    reportService: new ReportService({ appointments, invoices, clinicTime }),
    reminders: new ReminderJob({ appointments, settings, clock, clinicTime, log }),
  };
}

function createApp(options = {}) {
  const clinic = createClinic(options);
  const app = express();
  app.set('x-powered-by', false);
  app.set('strict routing', true);
  app.locals.clinic = clinic;

  app.use(authenticate(clinic.tokens));
  app.use(accessRules());
  app.use(attachCurrentUser(clinic.repositories));

  app.use('/api', authRoutes(clinic));
  app.use('/api/doctors', doctorRoutes(clinic));
  app.use('/api/appointments', appointmentRoutes(clinic));
  app.use('/api/patients', patientRoutes(clinic));
  app.use('/api/invoices', invoiceRoutes(clinic));
  app.use('/api/reports', reportRoutes(clinic));
  app.use('/api/admin', adminRoutes(clinic));

  app.use(notFound);
  app.use(errorHandler(clinic.log));
  return app;
}

module.exports = { createApp, createClinic };
