function minChanges(nums, k) {
  // V is the smallest power of two above every value, 1024 at most: no XOR of the values reaches it.
  const top = Math.max(...nums);
  let V = 1;
  while (V < 1024 && V <= top) V *= 2;
  const INF = 1000000000;
  const n = nums.length;
  let dp = new Array(V).fill(INF);
  dp[0] = 0;
  for (let j = 0; j < k; j++) {
    const cnt = new Map();
    let size = 0;
    for (let i = j; i < n; i += k) {
      size++;
      cnt.set(nums[i], (cnt.get(nums[i]) || 0) + 1);
    }
    // A value no position in the group holds costs size; the cheapest state covers every value not present.
    const cheapest = Math.min(...dp);
    let cost = size;
    const fresh = new Array(V).fill(cheapest + cost);
    for (const [v, c] of cnt) {
      cost = size - c;
      for (let x = 0; x < V; x++) {
        const cand = dp[x ^ v] + cost;
        if (cand < fresh[x]) fresh[x] = cand;
      }
    }
    dp = fresh;
  }
  return dp[0];
}
