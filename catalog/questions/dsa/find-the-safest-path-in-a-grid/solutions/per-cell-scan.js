function maximumSafenessFactor(grid) {
  const n = grid.length;
  const thieves = [];
  for (let r = 0; r < n; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) {
        thieves.push([r, c]);
      }
    }
  }

  const dist = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let r = 0; r < n; r++) {
    for (let c = 0; c < n; c++) {
      let nearest = Infinity;
      for (const [tr, tc] of thieves) {
        const gap = Math.abs(r - tr) + Math.abs(c - tc);
        nearest = Math.min(nearest, gap);
      }
      dist[r][c] = nearest;
    }
  }

  // A heap of [score, row, column], the highest score at index 0.
  const pq = [];
  const push = (entry) => {
    pq.push(entry);
    let i = pq.length - 1;
    while (i > 0) {
      const up = (i - 1) >> 1;
      if (pq[up][0] >= pq[i][0]) break;
      [pq[up], pq[i]] = [pq[i], pq[up]];
      i = up;
    }
  };
  const pop = () => {
    const top = pq[0];
    const last = pq.pop();
    if (pq.length > 0) {
      pq[0] = last;
      let i = 0;
      while (true) {
        const left = 2 * i + 1, right = left + 1;
        let most = i;
        if (left < pq.length && pq[left][0] > pq[most][0]) most = left;
        if (right < pq.length && pq[right][0] > pq[most][0]) most = right;
        if (most === i) break;
        [pq[most], pq[i]] = [pq[i], pq[most]];
        i = most;
      }
    }
    return top;
  };

  const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
  const maxSafe = Array.from({ length: n }, () => new Array(n).fill(-1));
  push([dist[0][0], 0, 0]);
  maxSafe[0][0] = dist[0][0];
  while (pq.length > 0) {
    const [d, r, c] = pop();
    if (r === n - 1 && c === n - 1) {
      return d;
    }
    for (const [dr, dc] of dirs) {
      const nr = r + dr, nc = c + dc;
      if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
        const nxt = Math.min(d, dist[nr][nc]);
        if (nxt > maxSafe[nr][nc]) {
          maxSafe[nr][nc] = nxt;
          push([nxt, nr, nc]);
        }
      }
    }
  }
  return 0;
}
