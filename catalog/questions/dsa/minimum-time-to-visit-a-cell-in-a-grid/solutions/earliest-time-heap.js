function minimumTime(grid) {
  const m = grid.length, n = grid[0].length;
  // If both neighbours of the start are still closed at second 1, there is nowhere to step.
  if (grid[0][1] > 1 && grid[1][0] > 1) return -1;
  // The earliest second you can stand on each cell.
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
    const found = []; // the cells given a second from here: row, column, step, opens, arrive
    if (t > best[r][c]) continue;
    if (r === m - 1 && c === n - 1) return t;
    const step = t + 1; // the first second you could step to a neighbour
    for (let d = 0; d < 4; d++) {
      const nr = r + dr[d], nc = c + dc[d];
      if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
      const opens = grid[nr][nc];
      let arrive = step;
      // Stepping back and forth costs two seconds at a time, so a closed cell is
      // entered when it opens if that is an even wait, and one second later if not.
      if (opens > step) arrive = (opens - step) % 2 === 0 ? opens : opens + 1;
      if (arrive < best[nr][nc]) {
        found.push([nr, nc, step, opens, arrive]);
        best[nr][nc] = arrive;
        push([arrive, nr, nc]);
      }
    }
  }
  return -1;
}
