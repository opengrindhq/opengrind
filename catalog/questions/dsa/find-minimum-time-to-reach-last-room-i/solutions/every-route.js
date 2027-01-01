function minTimeToReach(moveTime) {
  const rows = moveTime.length;
  const cols = moveTime[0].length;
  const onRoute = Array.from({ length: rows }, () => new Array(cols).fill(false));
  const dr = [1, -1, 0, 0];
  const dc = [0, 0, 1, -1];

  // The earliest second in the last room, from room (i, j) at second now.
  const walk = (i, j, now) => {
    const atEnd = i === rows - 1 && j === cols - 1;
    if (atEnd) return now;
    onRoute[i][j] = true;
    let earliest = Infinity;
    for (let d = 0; d < 4; d++) {
      const x = i + dr[d];
      const y = j + dc[d];
      if (x < 0 || x >= rows || y < 0 || y >= cols || onRoute[x][y]) continue;
      const start = Math.max(now, moveTime[x][y]); // wait for the room to open
      earliest = Math.min(earliest, walk(x, y, start + 1));
    }
    onRoute[i][j] = false;
    return earliest;
  };

  return walk(0, 0, 0);
}
