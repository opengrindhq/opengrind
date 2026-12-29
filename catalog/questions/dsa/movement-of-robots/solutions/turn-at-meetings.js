function sumDistance(nums, s, d) {
  const MOD = 1000000007;
  const n = nums.length;
  const order = nums.map((_, i) => i).sort((a, b) => nums[a] - nums[b]);
  const at = order.map((i) => nums[i]); // where each robot is, from left to right
  const way = order.map((i) => (s[i] === "R" ? 1 : -1));
  let t = 0;
  while (t < d) {
    // Only neighbours that face each other can meet, and they close in at 2 units a second.
    let wait = d - t;
    for (let i = 0; i + 1 < n; i++) {
      if (way[i] > way[i + 1]) wait = Math.min(wait, (at[i + 1] - at[i]) / 2);
    }
    for (let i = 0; i < n; i++) at[i] += way[i] * wait;
    for (let i = 0; i + 1 < n; i++) {
      if (at[i] === at[i + 1]) {
        way[i] = -1; // they met, so both turn around
        way[i + 1] = 1;
      }
    }
    t += wait;
  }

  let total = 0;
  for (let i = 0; i + 1 < n; i++) {
    for (let j = i + 1; j < n; j++) {
      total = (total + at[j] - at[i]) % MOD;
    }
  }
  return total;
}
