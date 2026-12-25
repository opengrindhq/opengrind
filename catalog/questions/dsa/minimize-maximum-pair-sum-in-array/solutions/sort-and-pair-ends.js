function minPairSum(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  const n = ordered.length;
  const half = n / 2;
  let best = 0;
  for (let i = 0; i < half; i++) {
    const j = n - 1 - i;
    const smaller = ordered[i];
    const larger = ordered[j];
    const score = smaller + larger;
    // The answer is the largest score, which may come from any pair.
    best = Math.max(best, score);
  }
  return best;
}
