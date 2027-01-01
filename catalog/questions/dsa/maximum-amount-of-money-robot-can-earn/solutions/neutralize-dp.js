function maximumAmount(coins) {
  const NEG = -Infinity; // No route gets here with exactly this many tools used.
  const m = coins.length, n = coins[0].length;
  // One entry for each column: the best totals with 0, 1 and 2 tools used.
  let prev = Array.from({ length: n }, () => [NEG, NEG, NEG]);
  for (let i = 0; i < m; i++) {
    const cur = new Array(n);
    for (let j = 0; j < n; j++) {
      const v = coins[i][j];
      const above = prev[j];
      const left = j > 0 ? cur[j - 1] : [NEG, NEG, NEG];
      const arrive = [NEG, NEG, NEG];
      for (let k = 0; k < 3; k++) arrive[k] = Math.max(above[k], left[k]);
      if (i === 0 && j === 0) arrive[0] = 0;
      const best = [NEG, NEG, NEG];
      for (let k = 0; k < 3; k++) {
        // Take the cell's number, and the count stays the same.
        const take = arrive[k] + v;
        // Or stop the robber: the total stays the same, and the count goes up by one.
        const stop = v < 0 && k > 0 ? arrive[k - 1] : NEG;
        best[k] = Math.max(take, stop);
      }
      cur[j] = best;
    }
    prev = cur;
  }
  return Math.max(...prev[n - 1]);
}
