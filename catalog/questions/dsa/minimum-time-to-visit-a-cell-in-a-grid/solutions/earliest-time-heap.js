function minimumTime(grid) {
  const m = grid.length, n = grid[0].length;
  if (grid[0][1] > 1 && grid[1][0] > 1) return -1;
  const best = Array.from({ length: m }, () => new Array(n).fill(Infinity));
  best[0][0] = 0;

  // A small binary min-heap of [second, row, column] entries, ordered by the second.
  const heap = [];
  const push = (item) => {
    heap.push(item);
    let i = heap.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (heap[parent][0] <= heap[i][0]) break;
      [heap[parent], heap[i]] = [heap[i], heap[parent]];
      i = parent;
    }
  };
  const pop = () => {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
      heap[0] = last;
      let i = 0;
      for (;;) {
        const left = 2 * i + 1, right = left + 1;
        let smallest = i;
        if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
        if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
        if (smallest === i) break;
        [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
        i = smallest;
      }
    }
    return top;
  };

  push([0, 0, 0]);
  const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
  while (heap.length > 0) {
    const [t, r, c] = pop();
    if (t > best[r][c]) continue;
    if (r === m - 1 && c === n - 1) return t;
    for (let d = 0; d < 4; d++) {
      const nr = r + dr[d], nc = c + dc[d];
      if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
      let arrive = t + 1;
      const g = grid[nr][nc];
      if (g > arrive) arrive = (g - arrive) % 2 === 0 ? g : g + 1;
      if (arrive < best[nr][nc]) {
        best[nr][nc] = arrive;
        push([arrive, nr, nc]);
      }
    }
  }
  return -1;
}
