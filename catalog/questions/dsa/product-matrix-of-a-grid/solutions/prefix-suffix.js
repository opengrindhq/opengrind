function constructProductMatrix(grid) {
  const MOD = 12345;
  const n = grid.length, m = grid[0].length;
  const size = n * m;

  const flat = [];
  for (const row of grid)
    for (const v of row) flat.push(v % MOD);

  // prefix[k] is the product of the k values before position k, modulo MOD.
  const prefix = new Array(size + 1).fill(1);
  for (let i = 0; i < size; i++) {
    const end = i + 1;
    const left = prefix[i] * flat[i];
    prefix[end] = left % MOD;
  }

  // suffix[k] is the product of the values from position k to the end, modulo MOD.
  const suffix = new Array(size + 1).fill(1);
  for (let j = size - 1; j >= 0; j--) {
    const start = j + 1;
    const right = suffix[start] * flat[j];
    suffix[j] = right % MOD;
  }

  const answer = Array.from({ length: n }, () => new Array(m).fill(0));
  for (let k = 0; k < size; k++) {
    const r = Math.floor(k / m), c = k % m;
    const before = prefix[k], after = suffix[k + 1];
    const product = before * after;
    answer[r][c] = product % MOD;
  }
  return answer;
}
