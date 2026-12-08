// The depot's data, kept in memory: one table per kind of record, each row a plain object with an `id` the table
// gives it. A new store is empty; seed/demo.js fills it. The repositories are the only code that reads or writes it.
//
// Every read or write of a table is one access, and one access stands for one database query: the store counts them
// in `queryCount`, so a test can tell how many queries a request took (see test/support/depot.js).
const { ConstraintError } = require('../errors');

class Table {
  /** `unique` lists the columns, or groups of columns, no two rows may share the values of (null excepted). */
  constructor(name, store, { unique = [] } = {}) {
    this.name = name;
    this.store = store;
    this.unique = unique.map((columns) => (Array.isArray(columns) ? columns : [columns]));
    this.rows = new Map();
    this.nextId = 1;
  }

  insert(values) {
    this.store.countQuery();
    const row = { ...values, id: this.nextId };
    this.checkUnique(row);
    this.nextId += 1;
    this.rows.set(row.id, row);
    return { ...row };
  }

  update(values) {
    this.store.countQuery();
    if (!this.rows.has(values.id)) throw new ConstraintError(`${this.name} ${values.id} does not exist`);
    const row = { ...this.rows.get(values.id), ...values };
    this.checkUnique(row);
    this.rows.set(row.id, row);
    return { ...row };
  }

  get(id) {
    this.store.countQuery();
    const row = this.rows.get(id);
    return row ? { ...row } : null;
  }

  /** The rows with these ids, in id order: one access however many there are. */
  getMany(ids) {
    const wanted = new Set(ids);
    return this.where((row) => wanted.has(row.id));
  }

  /** Every row that passes `test`, in id order. */
  where(test = () => true) {
    this.store.countQuery();
    const found = [];
    for (const row of this.rows.values()) {
      if (test(row)) found.push({ ...row });
    }
    return found;
  }

  find(test) {
    this.store.countQuery();
    for (const row of this.rows.values()) {
      if (test(row)) return { ...row };
    }
    return null;
  }

  count(test = () => true) {
    this.store.countQuery();
    let n = 0;
    for (const row of this.rows.values()) {
      if (test(row)) n += 1;
    }
    return n;
  }

  checkUnique(row) {
    for (const columns of this.unique) {
      if (columns.some((column) => row[column] == null)) continue;
      for (const other of this.rows.values()) {
        if (other.id !== row.id && columns.every((column) => other[column] === row[column])) {
          throw new ConstraintError(`${this.name}.${columns.join('+')} ${columns.map((c) => row[c]).join('+')} is taken`);
        }
      }
    }
  }
}

class Store {
  constructor() {
    this.queryCount = 0;
    const table = (name, options) => new Table(name, this, options);
    this.users = table('user', { unique: ['email'] });
    this.categories = table('category', { unique: ['name'] });
    this.products = table('product', { unique: ['sku'] });
    this.locations = table('location', { unique: ['code'] });
    this.stock = table('stock', { unique: [['productId', 'locationId']] });
    this.orders = table('order', { unique: ['number'] });
    this.orderLines = table('order_line');
    this.reservations = table('reservation');
    this.returns = table('return');
    this.returnLines = table('return_line');
    this.refunds = table('refund');
  }

  countQuery() {
    this.queryCount += 1;
  }

  resetQueryCount() {
    this.queryCount = 0;
  }
}

function createStore() {
  return new Store();
}

module.exports = { createStore, Store, Table };
