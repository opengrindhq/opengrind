function answerQueries(nums, queries) {
  const pref = [...nums].sort((a, b) => a - b);
  for (let i = 1; i < pref.length; i++) {
    pref[i] += pref[i - 1];
  }
  return queries.map(q => {
    let lo = 0;
    let hi = pref.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (pref[mid] <= q) {
        lo = mid + 1;
      } else {
        hi = mid;
      }
    }
    return lo;
  });
}
