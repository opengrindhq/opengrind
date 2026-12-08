const { test } = require('node:test');
const assert = require('node:assert/strict');
const { parseLocalDateTime } = require('../src/util/dates');
const { TimeRange } = require('../src/util/time-range');

function at(start, minutes) {
  return TimeRange.of(parseLocalDateTime(start), minutes);
}

test('ranges that meet do not overlap', () => {
  assert.equal(at('2027-03-16T09:00', 30).overlaps(at('2027-03-16T09:30', 30)), false);
  assert.equal(at('2027-03-16T09:30', 30).overlaps(at('2027-03-16T09:00', 30)), false);
});

test('ranges that share a minute overlap', () => {
  assert.equal(at('2027-03-16T09:00', 30).overlaps(at('2027-03-16T09:29', 30)), true);
  assert.equal(at('2027-03-16T09:00', 60).overlaps(at('2027-03-16T09:15', 15)), true);
});

test('contains includes both ends', () => {
  assert.equal(at('2027-03-16T09:00', 60).contains(at('2027-03-16T09:30', 30)), true);
  assert.equal(at('2027-03-16T09:00', 60).contains(at('2027-03-16T09:45', 30)), false);
});

test('an empty range is refused', () => {
  assert.throws(() => at('2027-03-16T09:00', 0), RangeError);
});
