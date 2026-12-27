function dieSimulator(n, rollMax) {
  const MOD = 1000000007;
  // now[f][r] counts the sequences so far that end in face f + 1, rolled exactly r times in a row.
  let now = rollMax.map((limit) => new Array(limit + 1).fill(0));
  for (let f = 0; f < 6; f++) now[f][1] = 1;
  for (let roll = 2; roll <= n; roll++) {
    const before = now;
    let total = 0;
    for (const row of before) for (const v of row) total += v;
    total %= MOD;
    now = [];
    for (let face = 1; face <= 6; face++) {
      const limit = rollMax[face - 1];
      const old = before[face - 1];
      let own = 0;
      for (const v of old) own += v;
      const row = new Array(limit + 1).fill(0);
      row[1] = ((total - own) % MOD + MOD) % MOD; // a new run, after any other face
      for (let r = 2; r <= limit; r++) row[r] = old[r - 1]; // the same face again: its run is one longer
      now.push(row);
    }
  }
  let result = 0;
  for (const row of now) for (const v of row) result += v;
  return result % MOD;
}
