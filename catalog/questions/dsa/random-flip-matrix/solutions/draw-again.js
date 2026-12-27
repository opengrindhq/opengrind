class Solution {
  constructor(m, n) {
    this.rows = m;
    this.cols = n;
    this.taken = new Set();
  }

  flip() {
    // Draw until the cell is still 0.
    for (let draws = 1; ; draws++) {
      const row = Math.floor(Math.random() * this.rows);
      const col = Math.floor(Math.random() * this.cols);
      const cell = row * this.cols + col;
      if (!this.taken.has(cell)) {
        this.taken.add(cell);
        return [row, col];
      }
    }
  }

  reset() {
    this.taken = new Set();
  }
}
