function constructProductMatrix(grid) {
  const MOD = 12345;
  const n = grid.length, m = grid[0].length;
  const size = n * m;

  const flat = [];
  for (const row of grid)
    for (const v of row) flat.push(v % MOD);

  const answer = Array.from({ length: n }, () => new Array(m).fill(0));
  for (let k = 0; k < size; k++) {
    const r = Math.floor(k / m), c = k % m;
    let product = 1;
    for (let j = 0; j < size; j++)
      if (j !== k) product = product * flat[j] % MOD;
    answer[r][c] = product;
  }
  return answer;
}
