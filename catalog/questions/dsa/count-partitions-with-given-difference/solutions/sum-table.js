function countPartitions(arr, diff) {
  const MOD = 1000000007;
  const total = arr.reduce((a, b) => a + b, 0);
  // S1 adds up to diff more than S2, so total + diff is S1's sum twice.
  const doubled = total + diff;
  if (doubled % 2 !== 0 || diff > total) return 0;
  const target = doubled / 2;
  const ways = new Array(target + 1).fill(0);
  ways[0] = 1; // the empty choice reaches sum 0
  for (const value of arr) {
    // Going down, ways[rest] has not counted this value yet, so each position is used at most once.
    for (let s = target; s >= value; s--) {
      const rest = s - value;
      const skip = ways[s]; // value goes to S2
      const take = ways[rest]; // value goes to S1
      ways[s] = (skip + take) % MOD;
    }
  }
  return ways[target];
}
