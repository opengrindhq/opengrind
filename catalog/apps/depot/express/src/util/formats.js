// How the API writes times and days: UTC instants such as `2027-03-15T09:30:00Z` (with milliseconds only when there
// are some), and UTC days such as `2027-03-15`.

function instant(value) {
  if (value == null) return null;
  const text = value.toISOString();
  return value.getUTCMilliseconds() ? text : `${text.slice(0, 19)}Z`;
}

function day(value) {
  return value == null ? null : value.toISOString().slice(0, 10);
}

module.exports = { instant, day };
