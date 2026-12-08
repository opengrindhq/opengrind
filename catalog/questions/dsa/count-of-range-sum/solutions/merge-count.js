function countRangeSum(nums, lower, upper) {
  const prefix = new Array(nums.length + 1);
  prefix[0] = 0;
  for (let i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
  const scratch = new Array(prefix.length);

  function countPairs(lo, hi) {
    if (hi - lo <= 1) return 0;
    const mid = (lo + hi) >> 1;
    let count = countPairs(lo, mid) + countPairs(mid, hi);
    // Both halves are sorted now. For each right total, count the left totals in its window.
    let from = lo;
    let to = lo;
    for (let j = mid; j < hi; j++) {
      while (from < mid && prefix[from] < prefix[j] - upper) from++;
      while (to < mid && prefix[to] <= prefix[j] - lower) to++;
      count += to - from;
    }
    let i = lo;
    let k = mid;
    let t = lo;
    while (i < mid && k < hi) scratch[t++] = prefix[i] <= prefix[k] ? prefix[i++] : prefix[k++];
    while (i < mid) scratch[t++] = prefix[i++];
    while (k < hi) scratch[t++] = prefix[k++];
    for (let p = lo; p < hi; p++) prefix[p] = scratch[p];
    return count;
  }

  return countPairs(0, prefix.length);
}
