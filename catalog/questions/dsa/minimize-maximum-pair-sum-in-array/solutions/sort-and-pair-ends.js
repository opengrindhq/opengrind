function minPairSum(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  const n = ordered.length;
  let best = 0;
  for (let i = 0; i < n / 2; i++) {
    best = Math.max(best, ordered[i] + ordered[n - 1 - i]);
  }
  return best;
}
