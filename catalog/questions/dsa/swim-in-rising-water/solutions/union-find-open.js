function swimInWater(grid) {
  const n = grid.length;
  const where = new Array(n * n);
  for (let r = 0; r < n; r++) {
    for (let c = 0; c < n; c++) {
      where[grid[r][c]] = r * n + c;
    }
  }
  const parent = Array.from({ length: n * n }, (_, i) => i);
  const find = (x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };
  const opened = new Array(n * n).fill(false);
  const goal = n * n - 1;
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let t = 0; t < n * n; t++) {
    const cell = where[t];
    const r = Math.floor(cell / n), c = cell % n;
    opened[cell] = true;
    const joined = []; // heights of the open neighbours this cell links to
    for (const [dr, dc] of steps) {
      const nr = r + dr, nc = c + dc;
      if (nr >= 0 && nr < n && nc >= 0 && nc < n && opened[nr * n + nc]) {
        parent[find(cell)] = find(nr * n + nc);
        joined.push(grid[nr][nc]);
      }
    }
    const startGroup = find(0), finishGroup = find(goal);
    if (startGroup === finishGroup) {
      return t;
    }
  }
  return -1;
}
