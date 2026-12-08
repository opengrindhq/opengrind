const { User } = require('../models');
const { byId } = require('./rows');

/** Users. Like every repository, it answers asynchronously, as a database would. */
class UserRepository {
  constructor(store) {
    this.table = store.users;
  }

  async byId(id) {
    const row = this.table.get(id);
    return row && new User(row);
  }

  /** Many users in one access, by id. */
  async byIds(ids) {
    const rows = ids.length ? this.table.getMany(ids) : [];
    return new Map([...byId(rows)].map(([id, row]) => [id, new User(row)]));
  }

  async byEmail(email) {
    const row = this.table.find((u) => u.email === email);
    return row && new User(row);
  }

  async emailTaken(email) {
    return this.table.count((u) => u.email === email) > 0;
  }

  async insert(user) {
    return new User(this.table.insert(user));
  }
}

module.exports = { UserRepository };
