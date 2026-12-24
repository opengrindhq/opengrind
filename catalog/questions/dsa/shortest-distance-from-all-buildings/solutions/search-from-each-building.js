function shortestDistance(grid) {
  const m = grid.length, n = grid[0].length;
  const total = Array.from({ length: m }, () => new Array(n).fill(0)); // the distances added up so far
  const reach = Array.from({ length: m }, () => new Array(n).fill(0)); // how many buildings have reached the cell
  const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
  const buildings = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) buildings.push([r, c]);
    }
  }

  for (const [br, bc] of buildings) {
    const dist = Array.from({ length: m }, () => new Array(n).fill(-1));
    dist[br][bc] = 0;
    const queue = [[br, bc]];
    for (const [x, y] of queue) { // front to back, while new cells join the back
      const steps = dist[x][y] + 1;
      for (let k = 0; k < 4; k++) {
        const nx = x + dr[k], ny = y + dc[k];
        if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
        if (grid[nx][ny] !== 0 || dist[nx][ny] !== -1) continue;
        dist[nx][ny] = steps;
        total[nx][ny] += steps;
        reach[nx][ny] += 1;
        queue.push([nx, ny]);
      }
    }
  }

  let best = -1;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 0 && reach[r][c] === buildings.length) {
        if (best === -1 || total[r][c] < best) best = total[r][c];
      }
    }
  }
  return best;
}
