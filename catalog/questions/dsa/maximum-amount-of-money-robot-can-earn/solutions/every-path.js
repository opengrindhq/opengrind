function maximumAmount(coins) {
  const m = coins.length, n = coins[0].length;
  let best = -Infinity;
  const values = []; // The numbers on this route so far.

  function walk(i, j) {
    values.push(coins[i][j]);
    if (i === m - 1 && j === n - 1) {
      const plain = values.reduce((sum, x) => sum + x, 0);
      // The two robbers who take the most.
      const stopped = values.filter((x) => x < 0).sort((a, b) => a - b).slice(0, 2);
      const total = plain - stopped.reduce((sum, x) => sum + x, 0);
      best = Math.max(best, total);
    }
    if (i + 1 < m) walk(i + 1, j);
    if (j + 1 < n) walk(i, j + 1);
    values.pop();
  }

  walk(0, 0);
  return best;
}
