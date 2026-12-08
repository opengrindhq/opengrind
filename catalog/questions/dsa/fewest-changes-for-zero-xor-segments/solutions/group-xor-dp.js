function minChanges(nums, k) {
  const V = 1024;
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
    const fresh = new Array(V).fill(cheapest + size);
    for (const [v, c] of cnt) {
      const cost = size - c;
      for (let x = 0; x < V; x++) {
        const cand = dp[x ^ v] + cost;
        if (cand < fresh[x]) fresh[x] = cand;
      }
    }
    dp = fresh;
  }
  return dp[0];
}
