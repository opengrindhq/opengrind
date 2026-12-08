const { addMinutes } = require('./dates');

/**
 * A half-open range of local times: it contains its start and not its end, so two ranges that meet at one instant
 * (09:00-09:30 and 09:30-10:00) don't overlap.
 */
class TimeRange {
  constructor(start, end) {
    if (end <= start) {
      throw new RangeError(`a range must end after it starts: ${start.toISOString()} - ${end.toISOString()}`);
    }
    this.start = start;
    this.end = end;
    Object.freeze(this);
  }

  static of(start, minutes) {
    return new TimeRange(start, addMinutes(start, minutes));
  }

  overlaps(other) {
    return this.start < other.end && other.start < this.end;
  }

  contains(other) {
    return other.start >= this.start && other.end <= this.end;
  }

  /** The length in minutes. */
  minutes() {
    return (this.end - this.start) / 60000;
  }
}

module.exports = { TimeRange };
