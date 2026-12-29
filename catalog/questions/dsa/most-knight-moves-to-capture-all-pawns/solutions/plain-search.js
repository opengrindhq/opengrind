// Fewest knight moves from (sx, sy) to every cell, cell (x, y) stored as x * 50 + y.
function knightDistances(sx, sy) {
  const dist = new Array(2500).fill(-1);
  const dx = [1, 2, 2, 1, -1, -2, -2, -1];
  const dy = [2, 1, -1, -2, -2, -1, 1, 2];
  const queue = [sx * 50 + sy];
  dist[sx * 50 + sy] = 0;
  for (let head = 0; head < queue.length; head++) {
    const cur = queue[head];
    const x = Math.floor(cur / 50), y = cur % 50;
    for (let k = 0; k < 8; k++) {
      const nx = x + dx[k], ny = y + dy[k];
      if (nx >= 0 && nx < 50 && ny >= 0 && ny < 50 && dist[nx * 50 + ny] < 0) {
        dist[nx * 50 + ny] = dist[cur] + 1;
        queue.push(nx * 50 + ny);
      }
    }
  }
  return dist;
}

function maxMoves(kx, ky, positions) {
  const n = positions.length;
  const cells = [[kx, ky], ...positions];
  const cost = [];
  for (let a = 0; a <= n; a++) {
    const d = knightDistances(cells[a][0], cells[a][1]);
    cost.push(cells.map(([x, y]) => d[x * 50 + y]));
  }
  // The total of the rest of the game, with the pawns in left still standing and the knight at pos.
  function play(left, pos) {
    if (left.length === 0) return 0;
    const adaTurn = (n - left.length) % 2 === 0;
    const totals = left.map((j) => cost[pos][j] + play(left.filter((p) => p !== j), j));
    return adaTurn ? Math.max(...totals) : Math.min(...totals);
  }

  return play(Array.from({ length: n }, (_, j) => j + 1), 0);
}
