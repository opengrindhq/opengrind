function countPairsByDistance(n, x, y) {
  const a = Math.min(x, y), b = Math.max(x, y);
  const answer = new Array(n).fill(0);
  if (a === b) {
    for (let k = 1; k <= n; k++) answer[k - 1] = 2 * (n - k);
    return answer;
  }
  const ring = b - a + 1, left = a - 1, right = n - b;
  const half = Math.floor(ring / 2);
  const pairs = new Array(n + 4).fill(0);
  const around = new Array(half + 1).fill(0);

  // Two ring houses. Going once round meets each pair from both of its ends.
  for (let gap = 1; gap <= half; gap++) {
    around[gap] = 2 * gap < ring ? 2 : 1;
    const found = Math.floor(ring * around[gap] / 2);
    pairs[gap] += found;
  }

  for (const size of [left, right]) {
    // The tail's houses with the ring end it hangs from, then with each other.
    for (let d = 1; d <= size; d++) pairs[d] += 1;
    for (let d = 1; d < size; d++) pairs[d] += size - d;
    // The tail's houses with the ring houses t streets round from that end.
    const changes = new Array(n + 4).fill(0);
    const added = new Array(n + 4).fill(0);
    for (let t = 1; t <= half; t++) {
      const first = t + 1, last = t + size;
      changes[first] += around[t];
      changes[last + 1] -= around[t];
    }
    for (let k = 1; k <= n; k++) {
      added[k] = added[k - 1] + changes[k];
      pairs[k] += added[k];
    }
  }

  // One house in each tail, with the extra street between them.
  const jumps = new Array(n + 4).fill(0);
  for (let back = 1; back <= left; back++) {
    const near = back + 1 + 1, far = back + 1 + right;
    jumps[near] += 1;
    jumps[far + 1] -= 1;
  }
  const crossing = new Array(n + 4).fill(0);
  for (let k = 1; k <= n; k++) {
    crossing[k] = crossing[k - 1] + jumps[k];
    pairs[k] += crossing[k];
  }

  for (let k = 1; k <= n; k++) answer[k - 1] = 2 * pairs[k];
  return answer;
}
