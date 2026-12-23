function minWindowSubsequence(s1, s2) {
  const n = s1.length;
  const m = s2.length;
  // latest[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
  const latest = new Array(m + 1).fill(-1);
  let shortest = -1;
  let begin = -1;
  for (let i = 0; i < n; i++) {
    latest[0] = i;
    // Go backwards so latest[j - 1] still holds the value from before this letter.
    for (let j = m; j >= 1; j--) {
      if (s1[i] !== s2[j - 1] || latest[j - 1] < 0) continue;
      if (j === m) {
        const start = latest[m - 1];
        const length = i - start + 1;
        if (shortest < 0 || length < shortest || (length === shortest && start < begin)) {
          shortest = length;
          begin = start;
        }
      }
      latest[j] = Math.max(latest[j], latest[j - 1]);
    }
  }
  return shortest < 0 ? "" : s1.substring(begin, begin + shortest);
}
