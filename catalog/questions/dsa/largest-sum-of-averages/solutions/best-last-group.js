function largestSumOfAverages(nums, k) {
  const n = nums.length;
  const prefix = new Array(n + 1).fill(0);
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
  const neg = -Infinity;
  // best[i]: the best score for the first i elements, with the current number of groups.
  let best = new Array(n + 1).fill(neg);
  for (let i = 1; i <= n; i++) best[i] = prefix[i] / i;
  // Splitting a group never lowers the score, so using exactly k groups gives the best cut.
  for (let groups = 2; groups <= k; groups++) {
    const next = new Array(n + 1).fill(neg);
    for (let i = groups; i <= n; i++) {
      for (let j = groups - 1; j < i; j++) {
        const value = best[j] + (prefix[i] - prefix[j]) / (i - j);
        if (value > next[i]) next[i] = value;
      }
    }
    best = next;
  }
  return best[n];
}
