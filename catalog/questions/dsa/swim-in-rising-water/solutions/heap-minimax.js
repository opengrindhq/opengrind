function swimInWater(grid) {
  const n = grid.length;
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  const done = Array.from({ length: n }, () => new Array(n).fill(false));
  // Each entry is [time, row, column], the smallest time at index 0.
  const heap = [];
  const push = (entry) => {
    heap.push(entry);
    let i = heap.length - 1;
    while (i > 0) {
      const up = (i - 1) >> 1;
      if (heap[up][0] <= heap[i][0]) break;
      [heap[up], heap[i]] = [heap[i], heap[up]];
      i = up;
    }
  };
  const pop = () => {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
      heap[0] = last;
      let i = 0;
      while (true) {
        const left = 2 * i + 1, right = left + 1;
        let least = i;
        if (left < heap.length && heap[left][0] < heap[least][0]) least = left;
        if (right < heap.length && heap[right][0] < heap[least][0]) least = right;
        if (least === i) break;
        [heap[least], heap[i]] = [heap[i], heap[least]];
        i = least;
      }
    }
    return top;
  };
  push([grid[0][0], 0, 0]);
  while (heap.length > 0) {
    const [time, r, c] = pop();
    if (done[r][c]) {
      continue;
    }
    done[r][c] = true;
    if (r === n - 1 && c === n - 1) {
      return time;
    }
    for (const [dr, dc] of steps) {
      const nr = r + dr, nc = c + dc;
      if (nr >= 0 && nr < n && nc >= 0 && nc < n && !done[nr][nc]) {
        const height = grid[nr][nc];
        const wait = Math.max(time, height); // the tallest cell so far decides, not the sum
        push([wait, nr, nc]);
      }
    }
  }
  return -1;
}
