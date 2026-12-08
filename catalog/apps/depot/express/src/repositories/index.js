const { createStore } = require('./store');
const { UserRepository } = require('./users');
const { CategoryRepository } = require('./categories');
const { ProductRepository } = require('./products');
const { LocationRepository } = require('./locations');
const { StockRepository } = require('./stock');
const { OrderRepository } = require('./orders');
const { OrderLineRepository } = require('./order-lines');
const { ReservationRepository } = require('./reservations');
const { ReturnRequestRepository } = require('./returns');
const { RefundRepository } = require('./refunds');

/** Every repository over one store. */
function createRepositories(store = createStore()) {
  return {
    store,
    users: new UserRepository(store),
    categories: new CategoryRepository(store),
    products: new ProductRepository(store),
    locations: new LocationRepository(store),
    stock: new StockRepository(store),
    orders: new OrderRepository(store),
    orderLines: new OrderLineRepository(store),
    reservations: new ReservationRepository(store),
    returns: new ReturnRequestRepository(store),
    refunds: new RefundRepository(store),
  };
}

module.exports = { createRepositories };
