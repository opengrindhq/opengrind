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

  // A max-heap of [score, row, column], highest score on top.
  const heap = [];

  function push(entry) {
    let i = heap.length;
    heap.push(entry);
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (heap[parent][0] >= entry[0]) {
        break;
      }
      heap[i] = heap[parent];
      i = parent;
    }
    heap[i] = entry;
  }

  function pop() {
    const top = heap[0];
    const last = heap.pop();
    const size = heap.length;
    if (size > 0) {
      let i = 0;
      while (2 * i + 1 < size) {
        let child = 2 * i + 1;
        if (child + 1 < size && heap[child + 1][0] > heap[child][0]) {
          child++;
        }
        if (heap[child][0] <= last[0]) {
          break;
        }
        heap[i] = heap[child];
        i = child;
      }
      heap[i] = last;
    }
    return top;
  }

  const maxSafe = Array.from({ length: n }, () => new Int32Array(n).fill(-1));
  maxSafe[0][0] = dist[0][0];
  push([dist[0][0], 0, 0]);

  while (heap.length > 0) {
    const [d, r, c] = pop();
    if (d < maxSafe[r][c]) {
      continue;
    }
    if (r === n - 1 && c === n - 1) {
      return d;
    }
    for (let i = 0; i < 4; i++) {
      const nr = r + dr[i];
      const nc = c + dc[i];
      if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
        const next = Math.min(d, dist[nr][nc]);
        if (next > maxSafe[nr][nc]) {
          maxSafe[nr][nc] = next;
          push([next, nr, nc]);
        }
      }
    }
  }

  return 0;
}
