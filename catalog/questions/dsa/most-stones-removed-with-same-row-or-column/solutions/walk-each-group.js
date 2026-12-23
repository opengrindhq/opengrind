function removeStones(stones) {
  const n = stones.length;
  const seen = new Array(n).fill(false);
  let removed = 0;
  for (let start = 0; start < n; start++) {
    if (seen[start]) {
      continue;
    }
    seen[start] = true;
    const group = [start]; // in the order found; it grows while we go through it
    for (let i = 0; i < group.length; i++) {
      const current = group[i];
      const [x, y] = stones[current];
      for (let other = 0; other < n; other++) {
        const [row, col] = stones[other];
        if (!seen[other] && (row === x || col === y)) {
          seen[other] = true;
          group.push(other);
        }
      }
    }
    // Taken off last found first, every stone but the start still has its finder.
    removed += group.length - 1;
  }
  return removed;
}
