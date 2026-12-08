function minWindowSubsequence(s1, s2) {
  const n = s1.length;
  const m = s2.length;
  // best[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
  const best = new Array(m + 1).fill(-1);
  let bestLen = -1;
  let bestStart = -1;
  for (let i = 0; i < n; i++) {
    best[0] = i;
    // Go backwards so best[j - 1] still holds the value from before this letter.
    for (let j = m; j >= 1; j--) {
      if (s1[i] !== s2[j - 1] || best[j - 1] < 0) continue;
      if (j === m) {
        const start = best[m - 1];
        const len = i - start + 1;
        if (bestLen < 0 || len < bestLen || (len === bestLen && start < bestStart)) {
          bestLen = len;
          bestStart = start;
        }
      }
      best[j] = Math.max(best[j], best[j - 1]);
    }
  }
  return bestLen < 0 ? "" : s1.substring(bestStart, bestStart + bestLen);
}
