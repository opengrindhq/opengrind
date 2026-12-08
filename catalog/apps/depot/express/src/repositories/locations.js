const { Location } = require('../models');

const byCode = (a, b) => (a.code < b.code ? -1 : a.code > b.code ? 1 : 0);

class LocationRepository {
  constructor(store) {
    this.table = store.locations;
  }

  async allByCode() {
    return this.table.where().sort(byCode).map((row) => new Location(row));
  }

  async byId(id) {
    const row = this.table.get(id);
    return row && new Location(row);
  }
}

module.exports = { LocationRepository, byCode };
