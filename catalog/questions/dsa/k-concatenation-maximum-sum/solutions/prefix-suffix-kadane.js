function kConcatenationMaxSum(arr, k) {
  const MOD = 1000000007;
  // Largest sum of a block, the empty block included.
  const bestBlock = (values) => {
    let best = 0, current = 0;
    for (const x of values) {
      current = Math.max(0, current + x);
      best = Math.max(best, current);
    }
    return best;
  };
  if (k === 1) {
    return bestBlock(arr) % MOD;
  }
  let total = 0, prefix = 0, bestPrefix = 0;
  for (const x of arr) {
    total += x;
    prefix += x;
    bestPrefix = Math.max(bestPrefix, prefix);
  }
  let suffix = 0, bestSuffix = 0;
  for (let i = arr.length - 1; i >= 0; i--) {
    suffix += arr[i];
    bestSuffix = Math.max(bestSuffix, suffix);
  }
  const across = bestPrefix + bestSuffix + (k - 2) * Math.max(total, 0);
  return Math.max(bestBlock(arr.concat(arr)), across) % MOD;
}
