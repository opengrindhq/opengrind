function colorTheGrid(m, n) {
  const MOD = 1000000007;
  // A column is legal when no two cells in it match.
  const columns = [];
  const total = 3 ** m;
  for (let code = 0; code < total; code++) {
    const col = [];
    let c = code;
    for (let i = 0; i < m; i++) {
      col.push(c % 3);
      c = Math.floor(c / 3);
    }
    let ok = true;
    for (let i = 0; i + 1 < m; i++) {
      if (col[i] === col[i + 1]) ok = false;
    }
    if (ok) columns.push(col);
  }
  const v = columns.length;
  // Two columns can sit side by side when every row differs between them.
  const neighbours = [];
  for (let b = 0; b < v; b++) {
    const list = [];
    for (let a = 0; a < v; a++) {
      let ok = true;
      for (let i = 0; i < m; i++) {
        if (columns[a][i] === columns[b][i]) ok = false;
      }
      if (ok) list.push(a);
    }
    neighbours.push(list);
  }
  let dp = new Array(v).fill(1);
  for (let step = 1; step < n; step++) {
    dp = neighbours.map((list) => list.reduce((s, a) => s + dp[a], 0) % MOD);
  }
  return dp.reduce((s, x) => (s + x) % MOD, 0);
}
