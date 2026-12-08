function countSubsets(arr, k) {
  const MOD = 1000000007;
  const ways = new Array(k + 1).fill(0);
  ways[0] = 1;
  for (const value of arr) {
    for (let total = k; total >= value; total--) {
      ways[total] = (ways[total] + ways[total - value]) % MOD;
    }
  }
  return ways[k];
}
