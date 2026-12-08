// Fixed demo data for February and March 2027: four staff, four customers, nine products on five shelves, sixteen
// orders in every state and two returns. The README lists it. The ids are stable because the store starts empty and
// rows are inserted in this order.
//
// It writes the store's tables directly and at once, so the app has its data before it answers a request.
const { hashPasswordSync } = require('../security/passwords');

const JOINED = new Date('2027-01-10T09:00:00Z');

const PEOPLE = [
  ['admin@depot.test', 'Tess Morgan', 'ADMIN', 'admin-pass-1'],
  ['owen.price@depot.test', 'Owen Price', 'MANAGER', 'manager-pass-1'],
  ['lena.brandt@depot.test', 'Lena Brandt', 'PICKER', 'picker-pass-1'],
  ['sam.okoro@depot.test', 'Sam Okoro', 'PICKER', 'picker-pass-1'],
  ['june.park@mail.test', 'June Park', 'CUSTOMER', 'customer-pass-1'],
  ['marco.diaz@mail.test', 'Marco Diaz', 'CUSTOMER', 'customer-pass-1'],
  ['aisha.bello@mail.test', 'Aisha Bello', 'CUSTOMER', 'customer-pass-1'],
  ['tom.weber@mail.test', 'Tom Weber', 'CUSTOMER', 'customer-pass-1'],
];

// sku, name, category id, price in cents, on sale
const PRODUCTS = [
  ['KIT-MUG-01', 'Stoneware mug', 1, 1200, true],
  ['KIT-KTL-02', 'Kettle, 1.5 litres', 1, 3900, true],
  ['KIT-BRD-03', 'Oak cutting board', 1, 2450, true],
  ['DSK-LMP-01', 'Desk lamp', 2, 3200, true],
  ['DSK-NTB-02', 'Dot-grid notebook', 2, 650, true],
  ['DSK-PEN-03', 'Fountain pen', 2, 1800, true],
  ['OUT-BTL-01', 'Steel water bottle', 3, 1500, true],
  ['OUT-TNT-02', 'Two-person tent', 3, 12900, true],
  ['OUT-LNT-03', 'Camping lantern', 3, 2200, false],
];

const LOCATIONS = [
  ['A-01', 'Aisle A, bay 1'],
  ['A-02', 'Aisle A, bay 2'],
  ['B-01', 'Aisle B, bay 1'],
  ['B-02', 'Aisle B, bay 2'],
  ['C-01', 'Aisle C, bulky goods'],
];

// product id, location id, on hand; the stock ids follow these rows
const SHELVES = [
  [1, 1, 30], [1, 4, 10], [2, 1, 8], [3, 4, 4], [3, 5, 6], [4, 2, 3], [5, 3, 50], [6, 1, 12],
  [7, 5, 25], [8, 5, 2], [9, 4, 1],
];

// Where each customer's orders go, by user id.
const ADDRESSES = {
  5: ['June Park', '12 Alder Street', 'Millbrook', 'MB1 2AA'],
  6: ['Marco Diaz', '4 Quarry Lane', 'Easton', 'EA4 7QL'],
  7: ['Aisha Bello', '88 Harbour Road', 'Saltmere', 'SM2 8HR'],
  8: ['Tom Weber', '3 Mill Court', 'Millbrook', 'MB3 1MC'],
};

const LENA = 3;
const SAM = 4;
const JUNE = 5;
const MARCO = 6;
const AISHA = 7;
const TOM = 8;

function at(text) {
  return new Date(text);
}

function loadDemo(store, { passwordCost }) {
  if (store.users.count() > 0) return;

  const hashes = new Map();
  for (const [email, fullName, role, password] of PEOPLE) {
    if (!hashes.has(password)) hashes.set(password, hashPasswordSync(password, passwordCost));
    store.users.insert({ email, passwordHash: hashes.get(password), fullName, role, createdAt: JOINED });
  }
  for (const name of ['Kitchen', 'Desk', 'Outdoor']) store.categories.insert({ name });
  for (const [sku, name, categoryId, priceCents, active] of PRODUCTS) {
    store.products.insert({ sku, name, categoryId, priceCents, active });
  }
  for (const [code, description] of LOCATIONS) store.locations.insert({ code, description });
  for (const [productId, locationId, onHand] of SHELVES) {
    store.stock.insert({ productId, locationId, onHand, reserved: 0 });
  }
  history(store);
}

/** A new order with its lines, `[product id, units, unit price]`; shipping is 495 under 5000. */
function place(store, customerId, placedAt, ...lines) {
  const [shipName, shipLine1, shipCity, shipPostalCode] = ADDRESSES[customerId];
  const subtotalCents = lines.reduce((total, [, quantity, price]) => total + quantity * price, 0);
  const shippingCents = subtotalCents >= 5000 ? 0 : 495;
  const order = store.orders.insert({
    number: null, customerId, status: 'RESERVED', placedAt: at(placedAt), reservedUntil: null, paidAt: null,
    paymentReference: null, cancelledAt: null, pickedAt: null, pickedBy: null, shippedAt: null, carrier: null,
    trackingCode: null, shipName, shipLine1, shipCity, shipPostalCode, subtotalCents, shippingCents,
    totalCents: subtotalCents + shippingCents,
  });
  order.number = `D-${1000 + order.id}`;
  order.lines = lines.map(([productId, quantity, unitPriceCents]) => store.orderLines.insert({
    orderId: order.id, productId, quantity, unitPriceCents,
  }));
  return order;
}

/** Writes the order's own row; its lines were written when it was placed. */
function save(store, order) {
  const { lines, ...row } = order;
  store.orders.update(row);
}

function paid(order, paidAt) {
  Object.assign(order, { status: 'PAID', paidAt: at(paidAt), paymentReference: `PAY-${order.number}` });
}

function picked(order, pickedAt, pickerId) {
  Object.assign(order, { status: 'PICKED', pickedAt: at(pickedAt), pickedBy: pickerId });
}

function shipped(store, order, paidAt, pickedAt, pickerId, shippedAt) {
  paid(order, paidAt);
  picked(order, pickedAt, pickerId);
  Object.assign(order, { status: 'SHIPPED', shippedAt: at(shippedAt), carrier: 'standard',
    trackingCode: `TRK-${order.number.slice(2)}` });
  save(store, order);
}

/** The order's one line is held on the shelf with that stock id. */
function hold(store, order, stockId) {
  const [line] = order.lines;
  const shelf = store.stock.get(stockId);
  store.stock.update({ ...shelf, reserved: shelf.reserved + line.quantity });
  store.reservations.insert({ orderLineId: line.id, stockId, quantity: line.quantity, status: 'ACTIVE',
    createdAt: order.placedAt });
}

/** Paid and waiting to be picked, its stock held on the shelf with that stock id. */
function paidAndHeld(store, order, paidAt, stockId) {
  hold(store, order, stockId);
  paid(order, paidAt);
  save(store, order);
}

/** Not paid yet: held until `until`. */
function held(store, order, until, stockId) {
  hold(store, order, stockId);
  order.reservedUntil = at(until);
  save(store, order);
}

function history(store) {
  const o1 = place(store, JUNE, '2027-02-01T10:00:00Z', [1, 2, 1000], [5, 1, 650]);
  shipped(store, o1, '2027-02-01T10:05:00Z', '2027-02-02T08:00:00Z', LENA, '2027-02-02T15:00:00Z');
  const o2 = place(store, MARCO, '2027-02-20T11:00:00Z', [8, 1, 12900]);
  shipped(store, o2, '2027-02-20T11:02:00Z', '2027-02-22T09:00:00Z', SAM, '2027-02-22T16:00:00Z');
  const o3 = place(store, AISHA, '2027-03-01T09:15:00Z', [1, 3, 1000], [2, 1, 3900]);
  shipped(store, o3, '2027-03-01T09:20:00Z', '2027-03-02T08:30:00Z', LENA, '2027-03-02T14:00:00Z');
  const o4 = place(store, JUNE, '2027-03-05T18:00:00Z', [4, 1, 3200], [5, 2, 650]);
  shipped(store, o4, '2027-03-05T18:01:00Z', '2027-03-06T08:15:00Z', SAM, '2027-03-06T13:00:00Z');
  const o5 = place(store, TOM, '2027-03-08T12:00:00Z', [7, 2, 1500]);
  shipped(store, o5, '2027-03-08T12:03:00Z', '2027-03-09T08:00:00Z', LENA, '2027-03-09T12:30:00Z');
  const o6 = place(store, MARCO, '2027-03-09T20:00:00Z', [6, 1, 1800], [5, 1, 650]);
  shipped(store, o6, '2027-03-09T20:04:00Z', '2027-03-10T08:40:00Z', SAM, '2027-03-10T15:00:00Z');
  const o7 = place(store, AISHA, '2027-03-11T10:00:00Z', [3, 1, 2450]);
  paid(o7, '2027-03-11T10:01:00Z');
  picked(o7, '2027-03-12T09:00:00Z', LENA);
  save(store, o7);
  const o8 = place(store, TOM, '2027-03-12T14:00:00Z', [2, 1, 3900]);
  paidAndHeld(store, o8, '2027-03-12T14:05:00Z', 3);
  const o9 = place(store, JUNE, '2027-03-13T09:30:00Z', [1, 4, 1200]);
  paidAndHeld(store, o9, '2027-03-13T09:31:00Z', 1);
  const o10 = place(store, MARCO, '2027-03-14T16:00:00Z', [7, 2, 1500]);
  paidAndHeld(store, o10, '2027-03-14T16:10:00Z', 9);
  const o11 = place(store, AISHA, '2027-03-10T08:00:00Z', [8, 1, 12900]);
  Object.assign(o11, { status: 'CANCELLED', cancelledAt: at('2027-03-10T08:20:00Z') });
  save(store, o11);
  const o12 = place(store, TOM, '2027-03-11T12:00:00Z', [4, 1, 3200]);
  o12.status = 'EXPIRED';
  save(store, o12);
  const o13 = place(store, JUNE, '2027-03-15T08:50:00Z', [4, 2, 3200]);
  held(store, o13, '2027-03-15T09:20:00Z', 6);
  const o14 = place(store, MARCO, '2027-03-15T08:00:00Z', [5, 3, 650]);
  held(store, o14, '2027-03-15T08:30:00Z', 7);
  const o15 = place(store, TOM, '2027-02-25T10:00:00Z', [4, 1, 3200]);
  shipped(store, o15, '2027-02-25T10:01:00Z', '2027-02-26T08:00:00Z', SAM, '2027-02-26T11:00:00Z');
  const o16 = place(store, AISHA, '2027-03-14T18:00:00Z', [8, 1, 12900]);
  paidAndHeld(store, o16, '2027-03-14T18:02:00Z', 10);

  const leaking = store.returns.insert({ orderId: o5.id, status: 'REQUESTED', reason: 'The lid leaks',
    requestedAt: at('2027-03-12T10:00:00Z'), closedAt: null, note: null, refundCents: null });
  store.returnLines.insert({ returnId: leaking.id, orderLineId: o5.lines[0].id, quantity: 1, resellable: null });
  const pen = store.returns.insert({ orderId: o6.id, status: 'REFUNDED', reason: 'Changed my mind',
    requestedAt: at('2027-03-11T09:00:00Z'), closedAt: at('2027-03-13T11:00:00Z'), note: null, refundCents: 1800 });
  store.returnLines.insert({ returnId: pen.id, orderLineId: o6.lines[0].id, quantity: 1, resellable: true });
  store.refunds.insert({ orderId: o6.id, returnId: pen.id, amountCents: 1800, createdAt: at('2027-03-13T11:00:00Z') });
}

module.exports = { loadDemo };
