function minFlips(grid) {
  const m = grid.length, n = grid[0].length;
  const INF = Infinity;
  // cheapest[r]: fewest flips so far, when the 1s counted so far leave remainder r modulo 4.
  let cheapest = [0, INF, INF, INF];
  for (let i = 0; i < Math.floor((m + 1) / 2); i++) {
    const mirrorRow = m - 1 - i;
    const rows = mirrorRow === i ? [i] : [i, mirrorRow];
    for (let j = 0; j < Math.floor((n + 1) / 2); j++) {
      const mirrorCol = n - 1 - j;
      const cols = mirrorCol === j ? [j] : [j, mirrorCol];
      const size = rows.length * cols.length;
      let ones = 0;
      for (const r of rows) {
        for (const c of cols) {
          ones += grid[r][c];
        }
      }
      const zeros = size - ones;
      // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
      const costs = [ones, zeros];
      const nxt = [INF, INF, INF, INF];
      for (let r = 0; r < 4; r++) {
        if (cheapest[r] === INF) {
          continue;
        }
        for (let value = 0; value < 2; value++) {
          const t = (r + size * value) % 4;
          nxt[t] = Math.min(nxt[t], cheapest[r] + costs[value]);
        }
      }
      cheapest = nxt;
    }
  }
  return cheapest[0];
}
