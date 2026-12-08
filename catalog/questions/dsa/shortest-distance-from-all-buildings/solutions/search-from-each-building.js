function shortestDistance(grid) {
  const m = grid.length, n = grid[0].length;
  const total = Array.from({ length: m }, () => new Array(n).fill(0));
  const reach = Array.from({ length: m }, () => new Array(n).fill(0));
  const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
  let buildings = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] !== 1) continue;
      buildings++;
      const dist = Array.from({ length: m }, () => new Array(n).fill(-1));
      dist[r][c] = 0;
      const queue = [[r, c]];
      for (let head = 0; head < queue.length; head++) {
        const [x, y] = queue[head];
        for (let k = 0; k < 4; k++) {
          const nx = x + dr[k], ny = y + dc[k];
          if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
          if (grid[nx][ny] !== 0 || dist[nx][ny] !== -1) continue;
          dist[nx][ny] = dist[x][y] + 1;
          total[nx][ny] += dist[nx][ny];
          reach[nx][ny] += 1;
          queue.push([nx, ny]);
        }
      }
    }
  }

  let best = -1;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 0 && reach[r][c] === buildings) {
        if (best === -1 || total[r][c] < best) best = total[r][c];
      }
    }
  }
  return best;
}
