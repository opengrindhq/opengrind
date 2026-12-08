// The clinic's data, kept in memory: one table per kind of record, each row a plain object with an `id` the table
// gives it. A new store is empty; seed/demo.js fills it. The repositories are the only code that reads or writes it.
const { ConstraintError } = require('../errors');

class Table {
  /** `unique` lists the columns no two rows may share a value of (null excepted). */
  constructor(name, { unique = [] } = {}) {
    this.name = name;
    this.unique = unique;
    this.rows = new Map();
    this.nextId = 1;
  }

  insert(values) {
    const row = { ...values, id: this.nextId };
    this.checkUnique(row);
    this.nextId += 1;
    this.rows.set(row.id, row);
    return { ...row };
  }

  update(values) {
    if (!this.rows.has(values.id)) throw new ConstraintError(`${this.name} ${values.id} does not exist`);
    const row = { ...this.rows.get(values.id), ...values };
    this.checkUnique(row);
    this.rows.set(row.id, row);
    return { ...row };
  }

  get(id) {
    const row = this.rows.get(id);
    return row ? { ...row } : null;
  }

  /** Every row that passes `test`, in id order. */
  where(test = () => true) {
    const found = [];
    for (const row of this.rows.values()) {
      if (test(row)) found.push({ ...row });
    }
    return found;
  }

  find(test) {
    for (const row of this.rows.values()) {
      if (test(row)) return { ...row };
    }
    return null;
  }

  count(test = () => true) {
    let n = 0;
    for (const row of this.rows.values()) {
      if (test(row)) n += 1;
    }
    return n;
  }

  deleteWhere(test) {
    for (const [id, row] of this.rows) {
      if (test(row)) this.rows.delete(id);
    }
  }

  checkUnique(row) {
    for (const column of this.unique) {
      if (row[column] == null) continue;
      for (const other of this.rows.values()) {
        if (other.id !== row.id && other[column] === row[column]) {
          throw new ConstraintError(`${this.name}.${column} ${row[column]} is taken`);
        }
      }
    }
  }
}

function createStore() {
  return {
    users: new Table('user', { unique: ['email'] }),
    doctors: new Table('doctor', { unique: ['userId'] }),
    workingHours: new Table('working_hours'),
    patients: new Table('patient', { unique: ['userId'] }),
    appointments: new Table('appointment'),
    invoices: new Table('invoice', { unique: ['number', 'appointmentId'] }),
    invoiceLines: new Table('invoice_line'),
  };
}

module.exports = { createStore, Table };
