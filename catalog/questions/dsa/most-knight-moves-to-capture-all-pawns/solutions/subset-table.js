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
  const full = (1 << n) - 1;
  // value[mask][pos]: the total of the rest of the game when the pawns in mask are left and the knight stands at pos.
  const value = new Array(1 << n);
  value[0] = new Array(n + 1).fill(0);
  // Taking a pawn makes the mask smaller, so every row a mask reads is already filled.
  for (let mask = 1; mask <= full; mask++) {
    let pop = 0;
    for (let t = mask; t; t &= t - 1) pop++;
    const adaTurn = (n - pop) % 2 === 0;
    const row = new Array(n + 1).fill(0);
    for (let pos = 0; pos <= n; pos++) {
      if (pos > 0 && ((mask >> (pos - 1)) & 1)) continue;
      let found = false, best = 0;
      for (let j = 0; j < n; j++) {
        if (!((mask >> j) & 1)) continue;
        const total = cost[pos][j + 1] + value[mask ^ (1 << j)][j + 1];
        if (!found || (adaTurn ? total > best : total < best)) {
          best = total;
          found = true;
        }
      }
      row[pos] = best;
    }
    value[mask] = row;
  }
  return value[full][0];
}
