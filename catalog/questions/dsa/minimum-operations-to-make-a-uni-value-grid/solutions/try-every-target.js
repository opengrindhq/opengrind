function minOperations(grid, x) {
  const remainder = grid[0][0] % x;
  const steps = [];
  let low = Infinity;
  let high = -Infinity;
  for (const row of grid) {
    for (const v of row) {
      const leftover = v % x;
      // A move never changes a remainder, so these two cells can't meet.
      if (leftover !== remainder) return -1;
      const s = Math.floor(v / x);
      steps.push(s);
      low = Math.min(low, s);
      high = Math.max(high, s);
    }
  }
  let best = -1;
  for (let target = low; target <= high; target++) {
    const needs = steps.map((s) => Math.abs(s - target));
    let total = 0;
    for (const moves of needs) total += moves;
    if (best === -1 || total < best) best = total;
  }
  return best;
}
