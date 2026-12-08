function dieSimulator(n, rollMax) {
  const MOD = 1000000007;
  // ways[f][r]: sequences so far that end in face f, rolled exactly r times in a row.
  let ways = rollMax.map((cap) => {
    const row = new Array(cap + 1).fill(0);
    row[1] = 1;
    return row;
  });
  for (let step = 1; step < n; step++) {
    let total = 0;
    for (const row of ways) for (const v of row) total += v;
    total %= MOD;
    ways = ways.map((prev, f) => {
      const cap = rollMax[f];
      const row = new Array(cap + 1).fill(0);
      let own = 0;
      for (const v of prev) own += v;
      row[1] = ((total - own) % MOD + MOD) % MOD;
      for (let r = 2; r <= cap; r++) row[r] = prev[r - 1];
      return row;
    });
  }
  let result = 0;
  for (const row of ways) for (const v of row) result += v;
  return result % MOD;
}
