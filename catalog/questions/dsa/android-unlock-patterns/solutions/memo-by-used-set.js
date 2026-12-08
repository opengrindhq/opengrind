function countPatterns(m, n) {
  // middle[a][b]: the dot a line from a to b passes over, or 0 when it passes over none.
  const middle = Array.from({ length: 10 }, () => new Array(10).fill(0));
  for (let a = 1; a <= 9; a++) {
    for (let b = 1; b <= 9; b++) {
      const ra = Math.floor((a - 1) / 3), ca = (a - 1) % 3;
      const rb = Math.floor((b - 1) / 3), cb = (b - 1) % 3;
      if (a !== b && (ra + rb) % 2 === 0 && (ca + cb) % 2 === 0) {
        middle[a][b] = Math.floor((ra + rb) / 2) * 3 + Math.floor((ca + cb) / 2) + 1;
      }
    }
  }

  const memo = new Map();
  // counts[t]: how many ways there are to add exactly t more dots after cur.
  function ways(used, cur) {
    const key = used * 10 + cur;
    if (memo.has(key)) return memo.get(key);
    const counts = new Array(10).fill(0);
    counts[0] = 1;
    for (let nxt = 1; nxt <= 9; nxt++) {
      if ((used >> nxt) & 1) continue;
      const mid = middle[cur][nxt];
      if (mid && !((used >> mid) & 1)) continue;
      const after = ways(used | (1 << nxt), nxt);
      for (let t = 0; t < 9; t++) counts[t + 1] += after[t];
    }
    memo.set(key, counts);
    return counts;
  }

  let total = 0;
  for (let length = m; length <= n; length++) {
    for (let start = 1; start <= 9; start++) {
      total += ways(1 << start, start)[length - 1];
    }
  }
  return total;
}
