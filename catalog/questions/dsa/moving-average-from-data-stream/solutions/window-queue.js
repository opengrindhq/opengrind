class MovingAverage {
  // The last `size` values, oldest first, and their total.
  constructor(size) {
    this.size = size;
    this.window = [];
    this.total = 0;
  }

  next(val) {
    this.window.push(val);
    this.total += val;
    if (this.window.length > this.size) this.total -= this.window.shift();
    const held = this.window.length;
    return this.total / held;
  }
}
