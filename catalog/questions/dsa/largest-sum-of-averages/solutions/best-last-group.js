function largestSumOfAverages(nums, k) {
  const n = nums.length;
  // prefix[i]: the sum of the first i elements, so any run's sum is one subtraction.
  const prefix = new Array(n + 1).fill(0);
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
  // best[i]: the best score for the first i elements, with the current number of groups.
  const neg = -Infinity;
  let best = new Array(n + 1).fill(neg);
  for (let i = 1; i <= n; i++) best[i] = prefix[i] / i;
  // Splitting a group never lowers the score, so using exactly k groups gives the best cut.
  for (let groups = 2; groups <= k; groups++) {
    const fewer = best; // the same scores with one group fewer
    best = new Array(n + 1).fill(neg);
    const earliest = groups - 1; // every group before the last needs an element
    for (let i = groups; i <= n; i++) {
      for (let j = earliest; j < i; j++) {
        // The last group is nums[j..i-1].
        const before = fewer[j];
        const average = (prefix[i] - prefix[j]) / (i - j);
        const score = before + average;
        best[i] = Math.max(best[i], score);
      }
    }
  }
  return best[n];
}
