function paintWalls(cost, time) {
  const n = cost.length;

  // best[c]: the cheapest set of paid walls so far that covers c walls, capped at n
  const best = new Array(n + 1).fill(Infinity);
  best[0] = 0;
  for (let i = 0; i < n; i++) {
    const gain = time[i] + 1;
    // Going from high coverage to low means each wall is used at most once.
    for (let covered = n; covered >= 0; covered--) {
      if (best[covered] === Infinity) continue;
      const reach = Math.min(n, covered + gain);
      best[reach] = Math.min(best[reach], best[covered] + cost[i]);
    }
  }
  return best[n];
}
