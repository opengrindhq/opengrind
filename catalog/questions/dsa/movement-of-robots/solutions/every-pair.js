function sumDistance(nums, s, d) {
  const MOD = 1000000007;
  const n = nums.length;
  // Walk every robot straight on, as if nobody ever turned around.
  const ends = nums.map((x, i) => (s[i] === "R" ? x + d : x - d));
  let total = 0;
  for (let i = 0; i < n - 1; i++) {
    for (let j = i + 1; j < n; j++) {
      const gap = Math.abs(ends[i] - ends[j]);
      total = (total + gap) % MOD;
    }
  }
  return total;
}
