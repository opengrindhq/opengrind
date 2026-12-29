function sumDistance(nums, s, d) {
  const MOD = 1000000007;
  const ends = nums.map((x, i) => (s[i] === "R" ? x + d : x - d));
  ends.sort((a, b) => a - b);

  let total = 0;
  let prefix = 0; // the sum of the earlier ends
  for (let i = 0; i < ends.length; i++) {
    const p = ends[i];
    // The distance from p to every earlier end, all at once.
    const block = p * i;
    const added = block - prefix;
    total = (total + added) % MOD;
    prefix += p;
  }
  return total;
}
