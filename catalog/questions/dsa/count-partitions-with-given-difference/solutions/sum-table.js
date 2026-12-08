function countPartitions(arr, diff) {
  const MOD = 1000000007;
  const total = arr.reduce((a, b) => a + b, 0);
  if ((total + diff) % 2 !== 0 || diff > total) return 0;
  const target = (total + diff) / 2;
  const ways = new Array(target + 1).fill(0);
  ways[0] = 1;
  for (const value of arr) {
    for (let s = target; s >= value; s--) {
      ways[s] = (ways[s] + ways[s - value]) % MOD;
    }
  }
  return ways[target];
}
