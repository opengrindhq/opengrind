function minimizeTheDifference(mat, target) {
  const maxTotal = 4900; // 70 rows, each adding at most 70
  let reachable = new Array(maxTotal + 1).fill(false);
  reachable[0] = true;
  for (const row of mat) {
    const next = new Array(maxTotal + 1).fill(false);
    for (const value of row) {
      for (let total = 0; total + value <= maxTotal; total++) {
        if (reachable[total]) next[total + value] = true;
      }
    }
    reachable = next;
  }
  let best = Infinity;
  for (let total = 0; total <= maxTotal; total++) {
    if (reachable[total]) best = Math.min(best, Math.abs(target - total));
  }
  return best;
}
