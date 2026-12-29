function minTimeToReach(moveTime) {
  const rows = moveTime.length;
  const cols = moveTime[0].length;
  // For room (r, c) and p: earliest second there after p moves, counted mod 2, where p = 0 means the next step costs 1.
  const best = new Float64Array(rows * cols * 2).fill(Infinity);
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
        const left = 2 * i + 1;
        const right = left + 1;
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
  const index = (r, c, p) => (r * cols + c) * 2 + p;
  best[index(0, 0, 0)] = 0;
  push([0, 0, 0, 0]);
  const dr = [1, -1, 0, 0];
  const dc = [0, 0, 1, -1];
  while (heap.length > 0) {
    const [time, r, c, parity] = pop();
    if (time > best[index(r, c, parity)]) continue;
    if (r === rows - 1 && c === cols - 1) return time;
    const step = parity === 0 ? 1 : 2;
    for (let d = 0; d < 4; d++) {
      const nr = r + dr[d];
      const nc = c + dc[d];
      if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
      const opens = moveTime[nr][nc];
      const start = Math.max(time, opens); // wait for the room to open
      const arrive = start + step;
      const nparity = 1 - parity;
      if (arrive < best[index(nr, nc, nparity)]) {
        best[index(nr, nc, nparity)] = arrive;
        push([arrive, nr, nc, nparity]);
      }
    }
  }
  return -1;
}
