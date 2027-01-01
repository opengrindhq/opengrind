function countLineups(n, k) {
  const MOD = 1000000007;
  // ways[seen]: lineups of the sticks so far in which `seen` sticks are seen
  let ways = [1]; // no sticks: one empty lineup, nothing seen
  for (let size = 1; size <= n; size++) {
    const places = size - 1; // places behind another stick for the new, shortest one
    const next = new Array(size + 1).fill(0);
    for (let seen = 1; seen <= size; seen++) {
      const first = ways[seen - 1]; // the new stick stands first, so one more is seen
      const same = seen < ways.length ? ways[seen] : 0;
      const behind = same * places; // it stands behind another stick, so nothing changes
      next[seen] = (first + behind) % MOD;
    }
    ways = next;
  }
  return ways[k];
}
