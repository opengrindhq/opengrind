class CountIntervals {
  constructor() {
    this.intervals = [];
  }

  add(left, right) {
    this.intervals.push([left, right]);
  }

  count() {
    if (this.intervals.length === 0) return 0;
    const ordered = [...this.intervals].sort((a, b) => a[0] - b[0]);
    let covered = 0; // how many integers the finished runs hold
    let [runLeft, runRight] = ordered[0]; // the run being grown
    for (const [left, right] of ordered) {
      if (left > runRight) {
        covered += runRight - runLeft + 1;
        runLeft = left;
        runRight = right;
      } else {
        runRight = Math.max(runRight, right);
      }
    }
    return covered + runRight - runLeft + 1;
  }
}
