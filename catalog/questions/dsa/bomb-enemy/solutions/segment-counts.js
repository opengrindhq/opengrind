function maxEnemyKills(grid) {
  const m = grid.length, n = grid[0].length;
  const rowKills = Array.from({ length: m }, () => new Array(n).fill(0));
  const colKills = Array.from({ length: m }, () => new Array(n).fill(0));
  // Each row: count a stretch from left up to right, the next wall or the edge.
  for (let r = 0; r < m; r++) {
    let j = 0;
    while (j < n) {
      if (grid[r][j] === 'W') { j++; continue; }
      let left = j, right = j, rowCount = 0;
      while (right < n && grid[r][right] !== 'W') {
        if (grid[r][right] === 'E') rowCount++;
        right++;
      }
      for (let k = left; k < right; k++) rowKills[r][k] = rowCount;
      j = right;
    }
  }
  // Each column: count a stretch from top down to bottom, the next wall or the edge.
  for (let c = 0; c < n; c++) {
    let i = 0;
    while (i < m) {
      if (grid[i][c] === 'W') { i++; continue; }
      let top = i, bottom = i, colCount = 0;
      while (bottom < m && grid[bottom][c] !== 'W') {
        if (grid[bottom][c] === 'E') colCount++;
        bottom++;
      }
      for (let k = top; k < bottom; k++) colKills[k][c] = colCount;
      i = bottom;
    }
  }
  let best = 0;
  for (let row = 0; row < m; row++) {
    for (let col = 0; col < n; col++) {
      if (grid[row][col] === '0') {
        const kills = rowKills[row][col] + colKills[row][col];
        best = Math.max(best, kills);
      }
    }
  }
  return best;
}
