function minOperations(grid, x) {
  const remainder = grid[0][0] % x;
  const steps = [];
  for (const row of grid) {
    for (const v of row) {
      if (v % x !== remainder) return -1;
      steps.push(Math.floor(v / x));
    }
  }
  steps.sort((a, b) => a - b);
  const middle = steps[Math.floor(steps.length / 2)];
  let total = 0;
  for (const s of steps) total += Math.abs(s - middle);
  return total;
}
