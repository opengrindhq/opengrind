// Small helpers the repositories share for turning records into rows and back.

/** What is saved of a record: its own fields, without the records read with it (`joined`). */
function columns(record, joined = []) {
  const row = { ...record };
  for (const name of joined) delete row[name];
  return row;
}

/** Rows by id, for joining. */
function byId(rows) {
  return new Map(rows.map((row) => [row.id, row]));
}

function unique(values) {
  return [...new Set(values)];
}

/** The total of `pick(item)` over the items. */
function sum(items, pick) {
  return items.reduce((total, item) => total + pick(item), 0);
}

module.exports = { columns, byId, unique, sum };
