function paintWalls(cost, time) {
  const n = cost.length;
  let best = null;
  for (let chosen = 1; chosen < 1 << n; chosen++) {
    // Bit i of chosen says whether the paid painter takes wall i.
    let paid = 0;
    let covered = 0;
    for (let i = 0; i < n; i++) {
      if ((chosen >> i) & 1) {
        paid += cost[i];
        covered += time[i] + 1;
      }
    }
    if (covered >= n && (best === null || paid < best)) best = paid;
  }
  return best;
}
