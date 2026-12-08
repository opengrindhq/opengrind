function jobSequencing(jobs) {
  const n = jobs.length;
  const parent = Array.from({ length: n + 1 }, (_, i) => i);
  const find = (s) => {
    while (parent[s] !== s) {
      parent[s] = parent[parent[s]];
      s = parent[s];
    }
    return s;
  };
  const ordered = [...jobs].sort((x, y) => y[2] - x[2]);
  let count = 0, total = 0;
  for (const [, deadline, profit] of ordered) {
    const slot = find(Math.min(deadline, n));
    if (slot > 0) {
      parent[slot] = slot - 1;
      count++;
      total += profit;
    }
  }
  return [count, total];
}
