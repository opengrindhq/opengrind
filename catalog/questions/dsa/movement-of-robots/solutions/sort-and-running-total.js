function sumDistance(nums, s, d) {
  const MOD = 1000000007;
  const pos = nums.map((x, i) => (s[i] === "R" ? x + d : x - d));
  pos.sort((a, b) => a - b);

  let total = 0;
  let prefix = 0;
  for (let i = 0; i < pos.length; i++) {
    // Distance from pos[i] to each earlier position, all added at once.
    total = (total + pos[i] * i - prefix) % MOD;
    prefix += pos[i];
  }
  return total;
}
