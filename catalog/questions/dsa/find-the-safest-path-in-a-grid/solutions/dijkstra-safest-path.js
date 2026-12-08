function maximumSafenessFactor(grid) {
  const n = grid.length;
  if (grid[0][0] === 1 || grid[n - 1][n - 1] === 1) {
    return 0;
  }

  const dist = Array.from({ length: n }, () => new Int32Array(n).fill(-1));
  let head = 0;
  const qR = [];
  const qC = [];

  for (let r = 0; r < n; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) {
        dist[r][c] = 0;
        qR.push(r);
        qC.push(c);
      }
    }
  }

  const dr = [-1, 1, 0, 0];
  const dc = [0, 0, -1, 1];

  while (head < qR.length) {
    const r = qR[head];
    const c = qC[head++];
    const d = dist[r][c];

    for (let i = 0; i < 4; i++) {
      const nr = r + dr[i];
      const nc = c + dc[i];
      if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] === -1) {
        dist[nr][nc] = d + 1;
        qR.push(nr);
        qC.push(nc);
      }
    }
  }

  function canReach(target) {
    if (dist[0][0] < target || dist[n - 1][n - 1] < target) {
      return false;
    }
    const visited = new Uint8Array(n * n);
    visited[0] = 1;
    const bqR = [0];
    const bqC = [0];
    let bHead = 0;

    while (bHead < bqR.length) {
      const r = bqR[bHead];
      const c = bqC[bHead++];
      if (r === n - 1 && c === n - 1) {
        return true;
      }
      for (let i = 0; i < 4; i++) {
        const nr = r + dr[i];
        const nc = c + dc[i];
        if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
          const idx = nr * n + nc;
          if (!visited[idx] && dist[nr][nc] >= target) {
            visited[idx] = 1;
            bqR.push(nr);
            bqC.push(nc);
          }
        }
      }
    }
    return false;
  }

  let low = 0;
  let high = 2 * n;
  let best = 0;

  while (low <= high) {
    const mid = Math.floor((low + high) / 2);
    if (canReach(mid)) {
      best = mid;
      low = mid + 1;
    } else {
      high = mid - 1;
    }
  }

  return best;
}
