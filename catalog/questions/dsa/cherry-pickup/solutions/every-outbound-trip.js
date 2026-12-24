const NONE = -10000; // no path reaches the cell: so low that no cherries can lift it to zero

// Most cherries on one right-or-down path from the top-left to the bottom-right, thorns blocked.
// Below zero when every such path is blocked. best[c] is for the c-th cell of the row being filled, from 1.
function bestReturn(grid) {
  const n = grid.length;
  const best = new Array(n + 1).fill(NONE);
  best[1] = 0;
  for (const row of grid) {
    for (let c = 1; c <= n; c++) {
      best[c] = row[c - 1] === -1 ? NONE : Math.max(best[c], best[c - 1]) + row[c - 1];
    }
  }
  return best[n];
}

// Moves to the next choice of which moves go down. False when there is none left.
function nextChoice(downs, moves) {
  const k = downs.length;
  let i = k - 1;
  while (i >= 0 && downs[i] === moves - k + i) i--;
  if (i < 0) return false;
  downs[i]++;
  for (let j = i + 1; j < k; j++) downs[j] = downs[j - 1] + 1;
  return true;
}

function cherryPickup(grid) {
  const n = grid.length;
  let answer = 0;
  const downs = Array.from({ length: n - 1 }, (_, i) => i);
  do {
    let r = 0, c = 0, next = 0;
    const trip = [[0, 0]];
    for (let t = 0; t < 2 * n - 2; t++) {
      if (next < n - 1 && downs[next] === t) {
        r++;
        next++;
      } else {
        c++;
      }
      trip.push([r, c]);
    }
    const blocked = trip.some(([row, col]) => grid[row][col] === -1);
    if (blocked) continue;
    const after = grid.map((row) => row.slice());
    let picked = 0;
    for (const [row, col] of trip) {
      picked += after[row][col];
      after[row][col] = 0;
    }
    const back = bestReturn(after);
    if (back >= 0) {
      const total = picked + back;
      answer = Math.max(answer, total);
    }
  } while (nextChoice(downs, 2 * n - 2));
  return answer;
}
