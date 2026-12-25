function minOperations(grid, x) {
  const remainder = grid[0][0] % x;
  const steps = [];
  for (const row of grid) {
    for (const v of row) {
      const leftover = v % x;
      // A move never changes a remainder, so these two cells can't meet.
      if (leftover !== remainder) return -1;
      steps.push(Math.floor(v / x));
    }
  }
  steps.sort((a, b) => a - b);
  const middle = Math.floor(steps.length / 2);
  const target = steps[middle];
  let total = 0;
  for (const s of steps) {
    const moves = Math.abs(s - target);
    total += moves;
  }
  return total;
}
