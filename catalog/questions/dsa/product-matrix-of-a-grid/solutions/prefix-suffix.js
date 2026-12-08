function constructProductMatrix(grid) {
  const MOD = 12345;
  const n = grid.length, m = grid[0].length;
  const total = n * m;

  const flat = new Array(total);
  for (let r = 0; r < n; r++)
    for (let c = 0; c < m; c++)
      flat[r * m + c] = grid[r][c] % MOD;

  const prefix = new Array(total + 1).fill(1);
  const suffix = new Array(total + 1).fill(1);
  for (let k = 0; k < total; k++)
    prefix[k + 1] = prefix[k] * flat[k] % MOD;
  for (let k = total - 1; k >= 0; k--)
    suffix[k] = suffix[k + 1] * flat[k] % MOD;

  const answer = [];
  for (let r = 0; r < n; r++) {
    const row = [];
    for (let c = 0; c < m; c++) {
      const k = r * m + c;
      row.push(prefix[k] * suffix[k + 1] % MOD);
    }
    answer.push(row);
  }
  return answer;
}
