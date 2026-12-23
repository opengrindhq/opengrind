function swimInWater(grid) {
  const n = grid.length;
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let t = 0; t < n * n; t++) {
    if (grid[0][0] > t) {
      continue;
    }
    const seen = Array.from({ length: n }, () => new Array(n).fill(false));
    seen[0][0] = true;
    const queue = [[0, 0]];
    for (let front = 0; front < queue.length; front++) {
      const [r, c] = queue[front];
      if (r === n - 1 && c === n - 1) {
        return t;
      }
      for (const [dr, dc] of steps) {
        const nr = r + dr, nc = c + dc;
        if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] <= t) {
          seen[nr][nc] = true;
          queue.push([nr, nc]);
        }
      }
    }
  }
  return -1;
}
