class Solution {
  constructor(m, n) {
    this.cols = n;
    this.total = m * n;
    this.freeCount = this.total;
    this.moved = new Map();
  }

  flip() {
    const r = Math.floor(Math.random() * this.freeCount);
    const idx = this.lookup(r);
    this.freeCount--;
    this.moved.set(r, this.lookup(this.freeCount));
    return [Math.floor(idx / this.cols), idx % this.cols];
  }

  reset() {
    this.freeCount = this.total;
    this.moved = new Map();
  }

  lookup(i) {
    return this.moved.has(i) ? this.moved.get(i) : i;
  }
}
