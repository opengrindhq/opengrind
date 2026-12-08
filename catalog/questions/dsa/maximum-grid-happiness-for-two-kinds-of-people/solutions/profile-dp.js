function getMaxGridHappiness(m, n, introvertsCount, extrovertsCount) {
  const I = introvertsCount, E = extrovertsCount;
  const NONE = -1;
  let width = 1;
  for (let i = 0; i < n - 1; i++) width *= 3;
  const states = width * 3;
  const newTable = () =>
    Array.from({ length: states }, () =>
      Array.from({ length: I + 1 }, () => new Array(E + 1).fill(NONE))
    );
  let best = newTable();
  best[0][0][0] = 0;
  for (let pos = 0; pos < m * n; pos++) {
    const col = pos % n;
    const nxt = newTable();
    for (let s = 0; s < states; s++) {
      const up = Math.floor(s / width);
      const left = col > 0 ? s % 3 : 0;
      const shifted = (s % width) * 3;
      for (let u = 0; u <= I; u++) {
        for (let v = 0; v <= E; v++) {
          const cur = best[s][u][v];
          if (cur === NONE) continue;
          nxt[shifted][u][v] = Math.max(nxt[shifted][u][v], cur);
          if (u < I) {
            nxt[shifted + 1][u + 1][v] = Math.max(nxt[shifted + 1][u + 1][v], cur + placedGain(1, up, left));
          }
          if (v < E) {
            nxt[shifted + 2][u][v + 1] = Math.max(nxt[shifted + 2][u][v + 1], cur + placedGain(2, up, left));
          }
        }
      }
    }
    best = nxt;
  }
  let answer = NONE;
  for (const grid of best) for (const row of grid) for (const value of row) answer = Math.max(answer, value);
  return answer;
}

function placedGain(kind, up, left) {
  let total = kind === 1 ? 120 : 40;
  for (const q of [up, left]) {
    if (q) {
      total += kind === 1 ? -30 : 20;
      total += q === 1 ? -30 : 20;
    }
  }
  return total;
}
