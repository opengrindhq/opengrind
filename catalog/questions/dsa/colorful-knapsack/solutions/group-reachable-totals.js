function fillKnapsack(m, capacity, weights, colors) {
  const groups = Array.from({ length: m }, () => []);
  weights.forEach((w, i) => groups[colors[i] - 1].push(w));
  let reachable = new Array(capacity + 1).fill(false);
  reachable[0] = true;
  for (const group of groups) {
    if (group.length === 0) return -1;
    const following = new Array(capacity + 1).fill(false);
    for (let t = 0; t <= capacity; t++) {
      if (!reachable[t]) continue;
      for (const w of group) {
        const total = t + w;
        if (total <= capacity) following[total] = true;
      }
    }
    reachable = following;
  }
  for (let best = capacity; best >= 0; best--) {
    if (reachable[best]) return capacity - best;
  }
  return -1;
}
