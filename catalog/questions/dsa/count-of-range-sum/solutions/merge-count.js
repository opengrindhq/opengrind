function countRangeSum(nums, lower, upper) {
  const prefix = new Array(nums.length + 1);
  prefix[0] = 0;
  for (let i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
  const merged = new Array(prefix.length);

  function countPairs(lo, hi) {
    if (hi - lo <= 1) return 0;
    const mid = (lo + hi) >> 1;
    const inside = countPairs(lo, mid) + countPairs(mid, hi);
    // Both halves are sorted now. For each right total, count the left totals in its window.
    // The right totals only grow, so first and past only move forward.
    let crossing = 0;
    let first = lo;
    let past = lo;
    for (let j = mid; j < hi; j++) {
      const right = prefix[j];
      const least = right - upper;
      const most = right - lower;
      while (first < mid && prefix[first] < least) first++;
      while (past < mid && prefix[past] <= most) past++;
      const matches = past - first;
      crossing += matches;
    }
    let i = lo;
    let k = mid;
    let t = lo;
    while (i < mid && k < hi) merged[t++] = prefix[i] <= prefix[k] ? prefix[i++] : prefix[k++];
    while (i < mid) merged[t++] = prefix[i++];
    while (k < hi) merged[t++] = prefix[k++];
    for (let p = lo; p < hi; p++) prefix[p] = merged[p];
    return inside + crossing;
  }

  return countPairs(0, prefix.length);
}
