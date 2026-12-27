class Solution {
  constructor(m, n) {
    this.cols = n;
    this.total = m * n;
    this.free = this.total;
    // slot -> the cell moved into it. A slot not in here stands for the cell with its own number.
    this.moved = new Map();
  }

  flip() {
    const slot = Math.floor(Math.random() * this.free);
    const cell = this.lookup(slot);
    this.free--;
    // The last slot drops out of the range, so its cell moves into the drawn slot.
    const lastSlot = this.free;
    const lastCell = this.lookup(lastSlot);
    this.moved.set(slot, lastCell);
    return [Math.floor(cell / this.cols), cell % this.cols];
  }

  reset() {
    this.free = this.total;
    this.moved = new Map();
  }

  lookup(slot) {
    return this.moved.has(slot) ? this.moved.get(slot) : slot;
  }
}
