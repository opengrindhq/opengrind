function maxEnemyKills(grid) {
  const m = grid.length;
  const n = grid[0].length;
  const rowKills = Array.from({ length: m }, () => new Array(n).fill(0));
  const colKills = Array.from({ length: m }, () => new Array(n).fill(0));
  for (let i = 0; i < m; i++) {
    let j = 0;
    while (j < n) {
      if (grid[i][j] === 'W') { j++; continue; }
      let end = j, count = 0;
      while (end < n && grid[i][end] !== 'W') {
        if (grid[i][end] === 'E') count++;
        end++;
      }
      for (let k = j; k < end; k++) rowKills[i][k] = count;
      j = end;
    }
  }
  for (let j = 0; j < n; j++) {
    let i = 0;
    while (i < m) {
      if (grid[i][j] === 'W') { i++; continue; }
      let end = i, count = 0;
      while (end < m && grid[end][j] !== 'W') {
        if (grid[end][j] === 'E') count++;
        end++;
      }
      for (let k = i; k < end; k++) colKills[k][j] = count;
      i = end;
    }
  }
  let best = 0;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      if (grid[i][j] === '0') best = Math.max(best, rowKills[i][j] + colKills[i][j]);
    }
  }
  return best;
}
