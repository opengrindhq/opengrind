class MovingAverage {
  constructor(size) {
    this.size = size;
    this.values = [];  // every value ever added
  }

  next(val) {
    this.values.push(val);
    const window = this.values.slice(-this.size);
    let total = 0;
    for (const v of window) {
      total += v;
    }
    const held = window.length;
    return total / held;
  }
}
