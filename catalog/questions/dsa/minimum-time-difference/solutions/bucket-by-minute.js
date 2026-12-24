function findMinDifference(timePoints) {
  const seen = new Array(1440).fill(false);
  for (const t of timePoints) {
    const minute = Number(t.slice(0, 2)) * 60 + Number(t.slice(3));
    // Two entries at the same minute give a gap of zero.
    if (seen[minute]) return 0;
    seen[minute] = true;
  }
  // Reading the flags from 0 to 1439 gives the times in order.
  const marked = [];
  for (let m = 0; m < 1440; m++) {
    if (seen[m]) marked.push(m);
  }
  // The gap across midnight, from the last marked minute back to the first.
  const wrap = marked[0] + 1440 - marked[marked.length - 1];
  let best = wrap;
  for (let i = 1; i < marked.length; i++) {
    const gap = marked[i] - marked[i - 1];
    best = Math.min(best, gap);
  }
  return best;
}
