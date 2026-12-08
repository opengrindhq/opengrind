function minimumEffortPath(heights) {
  const rows = heights.length, cols = heights[0].length;
  let highest = heights[0][0], lowest = heights[0][0];
  for (const row of heights) {
    for (const h of row) {
      highest = Math.max(highest, h);
      lowest = Math.min(lowest, h);
    }
  }
  const reachable = (limit) => {
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
    const frontier = [[0, 0]];
    seen[0][0] = true;
    for (let head = 0; head < frontier.length; head++) {
      const [r, c] = frontier[head];
      if (r === rows - 1 && c === cols - 1) {
        return true;
      }
      for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]
            && Math.abs(heights[nr][nc] - heights[r][c]) <= limit) {
          seen[nr][nc] = true;
          frontier.push([nr, nc]);
        }
      }
    }
    return false;
  };
  let low = 0, high = highest - lowest;
  while (low < high) {
    const mid = Math.floor((low + high) / 2);
    if (reachable(mid)) {
      high = mid;
    } else {
      low = mid + 1;
    }
  }
  return low;
}
