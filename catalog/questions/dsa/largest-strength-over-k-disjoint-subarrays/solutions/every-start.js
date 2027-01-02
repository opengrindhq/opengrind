function maximumStrength(nums, k) {
  const NEG = -Infinity;
  const n = nums.length;
  // best[j][m]: the best strength of j subarrays chosen from the first m elements.
  const best = Array.from({ length: k + 1 }, () => new Array(n + 1).fill(NEG));
  best[0].fill(0);
  // totals[j][s]: the best total when subarray j starts at s and runs up to the current element.
  const totals = Array.from({ length: k + 1 }, () => new Array(n).fill(NEG));
  for (let i = 0; i < n; i++) {
    const x = nums[i];
    for (let j = 1; j <= Math.min(k, i + 1); j++) {
      const weight = j % 2 === 1 ? k - j + 1 : -(k - j + 1);
      const push = weight * x;
      const before = best[j - 1][i]; // the j - 1 subarrays before this one, all ended before x
      totals[j][i] = before + push;
      let first = i;
      for (let start = j - 1; start < i; start++) {
        totals[j][start] += push;
        if (totals[j][start] > totals[j][first]) first = start;
      }
      const endingHere = totals[j][first];
      const leaveOut = best[j][i];
      best[j][i + 1] = Math.max(leaveOut, endingHere);
    }
  }
  return best[k][n];
}
