// Builds the depot's Express app: the settings and the clock, the store and its repositories, the services, and the
// routes behind the authentication and the access rules. Every call makes a new app with its own store, so the tests
// each start from the demo data.
const express = require('express');
const { clockFrom } = require('./config/clock');
const { loadSettings } = require('./config/settings');
const { errorHandler, notFound } = require('./errors');
const { createRepositories } = require('./repositories');
const { adminRoutes } = require('./routes/admin');
const { authRoutes } = require('./routes/auth');
const { catalogRoutes } = require('./routes/catalog');
const { fulfilmentRoutes } = require('./routes/fulfilment');
const { orderRoutes } = require('./routes/orders');
const { reportRoutes } = require('./routes/reports');
const { returnRoutes } = require('./routes/returns');
const { stockRoutes } = require('./routes/stock');
const { ReleaseJob } = require('./scheduler/release');
const { accessRules } = require('./security/access');
const { authenticate } = require('./security/authenticate');
const { attachCurrentUser } = require('./security/current-user');
const { TokenService } = require('./security/tokens');
const { loadDemo } = require('./seed/demo');
const { AuthService } = require('./services/auth');
const { CatalogService } = require('./services/catalog');
const { CheckoutService } = require('./services/checkout');
const { FulfilmentService } = require('./services/fulfilment');
const { OrderMapper } = require('./services/order-mapper');
const { OrderService } = require('./services/orders');
const { ReportService } = require('./services/reports');
const { ReturnService } = require('./services/returns');
const { StockService } = require('./services/stock');
const { createLogger } = require('./util/log');

/** Everything the app is made of, wired together. `options` override the settings; `clock` replaces the clock. */
function createDepot(options = {}) {
  const { clock: givenClock, ...overrides } = options;
  const settings = loadSettings(overrides);
  const clock = givenClock ?? clockFrom(settings);
  const log = createLogger(settings.logLevel);
  const repositories = createRepositories();
  if (settings.seed) loadDemo(repositories.store, settings);
  // Loading the demo data isn't a request: the count of store accesses starts after it.
  repositories.store.resetQueryCount();

  const { users, categories, products, locations, stock, orders, orderLines, reservations, returns, refunds } =
    repositories;
  const tokens = new TokenService(settings.tokenSecret, settings.tokenTtlMs, clock);
  const mapper = new OrderMapper();
  const stockService = new StockService({ stock, locations, products, reservations, log });
  const orderService = new OrderService({ orders, orderLines, refunds, stockService, reservations, mapper, clock });
  return {
    settings, clock, log, repositories, tokens,
    authService: new AuthService({ users, tokens, clock, settings }),
    catalogService: new CatalogService({ categories, products, stock }),
    stockService,
    checkoutService: new CheckoutService({ orders, products, users, stockService, mapper, settings, clock }),
    orderService,
    fulfilmentService: new FulfilmentService({ orders, reservations, orderService, stockService, mapper, clock }),
    returnService: new ReturnService({ returns, refunds, orderService, stockService, settings, clock }),
    reportService: new ReportService({ orders, refunds, stock }),
    releaseJob: new ReleaseJob({ orders, reservations, stockService, settings, clock, log }),
  };
}

function createApp(options = {}) {
  const depot = createDepot(options);
  const app = express();
  app.set('x-powered-by', false);
  app.set('strict routing', true);
  app.set('case sensitive routing', true);
  app.locals.depot = depot;

  app.use(authenticate(depot.tokens));
  app.use(accessRules());
  app.use(attachCurrentUser());

  app.use('/api', authRoutes(depot));
  app.use('/api', catalogRoutes(depot));
  app.use('/api', stockRoutes(depot));
  app.use('/api', orderRoutes(depot));
  app.use('/api', fulfilmentRoutes(depot));
  app.use('/api', returnRoutes(depot));
  app.use('/api/reports', reportRoutes(depot));
  app.use('/api/admin', adminRoutes(depot));

  app.use(notFound);
  app.use(errorHandler(depot.log));
  return app;
}

module.exports = { createApp, createDepot };
