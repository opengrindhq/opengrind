function countPartitions(arr, diff) {
  const MOD = 1000000007;
  const n = arr.length;
  let count = 0;
  for (let mask = 0; mask < 2 ** n; mask++) {
    // Bit i of mask says whether position i is in S1.
    const first = arr.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
    const second = arr.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 0);
    const firstSum = first.reduce((a, b) => a + b, 0);
    const secondSum = second.reduce((a, b) => a + b, 0);
    const gap = firstSum - secondSum;
    if (gap === diff) count++;
  }
  return count % MOD;
}
