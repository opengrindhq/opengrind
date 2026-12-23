function countSubsets(arr, k) {
  const MOD = 1000000007;
  const ways = new Array(k + 1).fill(0);
  ways[0] = 1; // the empty choice makes 0
  for (const value of arr) {
    // Walk the totals downwards, so each position is used at most once.
    for (let total = k; total >= value; total--) {
      const rest = total - value;
      const skip = ways[total]; // the subsets without this value
      const take = ways[rest]; // the subsets with it
      ways[total] = (skip + take) % MOD;
    }
  }
  return ways[k];
}
