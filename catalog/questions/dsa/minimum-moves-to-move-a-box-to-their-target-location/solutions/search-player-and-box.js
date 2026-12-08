/**
 * @param {string[][]} grid
 * @return {number}
 */
function minPushBox(grid) {
  const rows = grid.length, cols = grid[0].length, cells = rows * cols;
  const open = new Array(cells).fill(false);
  let start = 0, box = 0, target = 0;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const i = r * cols + c;
      const ch = grid[r][c];
      open[i] = ch !== '#';
      if (ch === 'S') start = i;
      else if (ch === 'B') box = i;
      else if (ch === 'T') target = i;
    }
  }
  const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
  const beside = [];
  for (let i = 0; i < cells; i++) {
    const row = [];
    for (let k = 0; k < 4; k++) {
      const r = Math.floor(i / cols) + dr[k], c = (i % cols) + dc[k];
      row.push(r >= 0 && r < rows && c >= 0 && c < cols ? r * cols + c : -1);
    }
    beside.push(row);
  }
  const seen = new Uint8Array(cells * cells);
  let level = [box * cells + start];
  let pushes = 0;
  while (level.length > 0) {
    const upcoming = [];
    for (let i = 0; i < level.length; i++) {
      const s = level[i];
      if (seen[s]) continue;
      seen[s] = 1;
      const b = Math.floor(s / cells), p = s % cells;
      if (b === target) return pushes;
      for (let k = 0; k < 4; k++) {
        const q = beside[p][k];
        if (q < 0 || !open[q]) continue;
        if (q !== b) {
          level.push(b * cells + q);
        } else {
          const nb = beside[b][k];
          if (nb >= 0 && open[nb]) upcoming.push(nb * cells + b);
        }
      }
    }
    level = upcoming;
    pushes++;
  }
  return -1;
}
