function maximumAmount(coins) {
  const NEG = -1e15;
  const m = coins.length, n = coins[0].length;
  let prev = null;
  for (let i = 0; i < m; i++) {
    const cur = new Array(n);
    for (let j = 0; j < n; j++) {
      const v = coins[i][j];
      const best = [NEG, NEG, NEG];
      const relax = (src) => {
        for (let k = 0; k < 3; k++) {
          if (src[k] === NEG) continue;
          best[k] = Math.max(best[k], src[k] + v);
          if (v < 0 && k < 2) best[k + 1] = Math.max(best[k + 1], src[k]);
        }
      };
      if (i === 0 && j === 0) relax([0, NEG, NEG]);
      if (i > 0) relax(prev[j]);
      if (j > 0) relax(cur[j - 1]);
      cur[j] = best;
    }
    prev = cur;
  }
  return Math.max(...prev[n - 1]);
}
