function minimumEffortPath(heights) {
  const rows = heights.length, cols = heights[0].length;
  let highest = heights[0][0], lowest = heights[0][0];
  for (const row of heights) {
    for (const h of row) {
      highest = Math.max(highest, h);
      lowest = Math.min(lowest, h);
    }
  }
  // Marks the cells found from the top-left over steps of at most limit. It stops at the corner.
  const flood = (limit) => {
    const reached = Array.from({ length: rows }, () => new Array(cols).fill(false));
    const queue = [[0, 0]];
    reached[0][0] = true;
    for (let head = 0; head < queue.length; head++) {
      const [r, c] = queue[head];
      if (r === rows - 1 && c === cols - 1) {
        break;
      }
      for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !reached[nr][nc]) {
          const step = Math.abs(heights[nr][nc] - heights[r][c]);
          if (step <= limit) {
            reached[nr][nc] = true;
            queue.push([nr, nc]);
          }
        }
      }
    }
    return reached;
  };
  let low = 0, high = highest - lowest;  // no step is bigger
  while (low < high) {
    const mid = Math.floor((low + high) / 2);
    const reached = flood(mid);
    if (reached[rows - 1][cols - 1]) {
      high = mid;  // every bigger limit works too
    } else {
      low = mid + 1;  // every smaller limit fails too
    }
  }
  return low;
}
