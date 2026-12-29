function minTimeToReach(moveTime) {
  const rows = moveTime.length;
  const cols = moveTime[0].length;
  const onRoute = Array.from({ length: rows }, () => new Array(cols).fill(false));
  const dr = [1, -1, 0, 0];
  const dc = [0, 0, 1, -1];

  // The earliest second in the last room, from room (r, c) at second time, when the next step costs step.
  const walk = (r, c, time, step) => {
    const atEnd = r === rows - 1 && c === cols - 1;
    if (atEnd) return time;
    onRoute[r][c] = true;
    let earliest = Infinity;
    for (let d = 0; d < 4; d++) {
      const nr = r + dr[d];
      const nc = c + dc[d];
      if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || onRoute[nr][nc]) continue;
      const start = Math.max(time, moveTime[nr][nc]); // wait for the room to open
      earliest = Math.min(earliest, walk(nr, nc, start + step, 3 - step));
    }
    onRoute[r][c] = false;
    return earliest;
  };

  return walk(0, 0, 0, 1);
}
