function containVirus(isInfected) {
  const grid = isInfected.map((row) => row.slice());
  const rows = grid.length;
  const cols = grid[0].length;
  const dy = [1, -1, 0, 0];
  const dx = [0, 0, 1, -1];
  let total = 0;
  for (;;) {
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
    const regions = [];
    for (let r = 0; r < rows; r++) {
      for (let c = 0; c < cols; c++) {
        if (grid[r][c] === 1 && !seen[r][c]) {
          const cells = [];
          const threatened = new Set();
          let walls = 0;
          const stack = [[r, c]];
          seen[r][c] = true;
          while (stack.length > 0) {
            const [y, x] = stack.pop();
            cells.push([y, x]);
            for (let d = 0; d < 4; d++) {
              const ny = y + dy[d];
              const nx = x + dx[d];
              if (ny < 0 || ny >= rows || nx < 0 || nx >= cols) continue;
              if (grid[ny][nx] === 0) {
                threatened.add(ny * cols + nx);
                walls += 1;
              } else if (grid[ny][nx] === 1 && !seen[ny][nx]) {
                seen[ny][nx] = true;
                stack.push([ny, nx]);
              }
            }
          }
          regions.push({ cells, threatened, walls });
        }
      }
    }
    let best = -1;
    for (let i = 0; i < regions.length; i++) {
      if (regions[i].threatened.size > 0 && (best < 0 || regions[i].threatened.size > regions[best].threatened.size)) {
        best = i;
      }
    }
    if (best < 0) return total;
    const needed = regions[best].walls;
    total += needed;
    for (const [y, x] of regions[best].cells) grid[y][x] = 2;
    regions.forEach((reg, i) => {
      if (i !== best) {
        for (const code of reg.threatened) grid[Math.floor(code / cols)][code % cols] = 1;
      }
    });
  }
}
