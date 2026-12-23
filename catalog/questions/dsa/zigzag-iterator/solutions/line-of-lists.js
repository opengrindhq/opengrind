class ZigzagIterator {
  constructor(v1, v2) {
    this.lists = [v1, v2];
    this.line = []; // [which list, position of its next value]
    for (let which = 0; which < 2; which++) {
      if (this.lists[which].length > 0) this.line.push([which, 0]);
    }
  }

  hasNext() {
    return this.line.length > 0;
  }

  next() {
    // The line never holds more than two entries, so shift is constant work.
    const [which, pos] = this.line.shift();
    const value = this.lists[which][pos];
    // Back in line only if the list still has a value to give.
    if (pos + 1 < this.lists[which].length) this.line.push([which, pos + 1]);
    return value;
  }
}
