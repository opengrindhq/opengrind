function distancesInside(start, mask, edges) {
  // Walk outward from start along roads whose both ends are in the group.
  const dist = new Map([[start, 0]]);
  const queue = [start];
  for (let head = 0; head < queue.length; head++) {
    const x = queue[head];
    for (const [u, v] of edges) {
      if (u !== x && v !== x) continue;
      const y = u === x ? v : u;
      if (((mask >> (y - 1)) & 1) === 1 && !dist.has(y)) {
        dist.set(y, dist.get(x) + 1);
        queue.push(y);
      }
    }
  }
  return dist;
}

function countConnectedGroups(n, edges) {
  const answer = new Array(n - 1).fill(0);
  for (let mask = 1; mask < (1 << n); mask++) {
    // Bit city - 1 of mask is set when the city is in the group.
    const group = [];
    for (let city = 1; city <= n; city++) {
      if ((mask >> (city - 1)) & 1) group.push(city);
    }
    const size = group.length;
    if (size < 2) continue;
    let spread = 0;
    let reached = 0;
    for (const start of group) {
      const dist = distancesInside(start, mask, edges);
      reached = dist.size;
      if (reached < size) break;
      spread = Math.max(spread, ...dist.values());
    }
    // A walk that misses a city means the group is not connected.
    if (reached === size) answer[spread - 1]++;
  }
  return answer;
}
