function valueAfterKSeconds(n, k) {
  const MOD = 1000000007;
  const cells = new Array(n).fill(1);
  for (let second = 1; second <= k; second++) {
    let total = 0;
    for (let i = 0; i < n; i++) {
      const left = total; // the cells before this one, already added up
      const own = cells[i]; // this cell's value before this second
      total = (left + own) % MOD;
      cells[i] = total;
    }
  }
  return cells[n - 1];
}
