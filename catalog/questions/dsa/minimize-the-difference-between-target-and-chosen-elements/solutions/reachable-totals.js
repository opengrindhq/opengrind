function minimizeTheDifference(mat, target) {
  const maxTotal = 4900; // 70 rows, each adding at most 70
  // reachable[t] is set when some choice of one number per row adds up to exactly t.
  let reachable = new Array(maxTotal + 1).fill(false);
  reachable[0] = true;
  for (const row of mat) {
    const nextReachable = new Array(maxTotal + 1).fill(false);
    for (const value of row) {
      for (let total = 0; total + value <= maxTotal; total++) {
        if (reachable[total]) nextReachable[total + value] = true;
      }
    }
    reachable = nextReachable;
  }
  let best = Infinity;
  for (let total = 0; total <= maxTotal; total++) {
    if (reachable[total]) {
      const gap = Math.abs(target - total);
      best = Math.min(best, gap);
    }
  }
  return best;
}
