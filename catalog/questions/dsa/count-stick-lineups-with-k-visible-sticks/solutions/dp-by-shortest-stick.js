function countLineups(n, k) {
  const MOD = 1000000007;
  let ways = [1];
  for (let size = 1; size <= n; size++) {
    const next = new Array(size + 1).fill(0);
    for (let seen = 1; seen <= size; seen++) {
      const behind = seen < ways.length ? ways[seen] * (size - 1) : 0;
      next[seen] = (ways[seen - 1] + behind) % MOD;
    }
    ways = next;
  }
  return ways[k];
}
