const MOD = 1000000007n;

// Products of two values near the modulus do not fit in a JavaScript number, so this uses BigInt throughout.
// A table holds four counts for a block of columns. In row 1, a horizontal pair took the left end column.
// In column 1, one took the right end column. Multiplying two tables joins their blocks.
function multiply(x, y) {
  const z = [[0n, 0n], [0n, 0n]];
  for (let i = 0; i < 2; i++) {
    for (let j = 0; j < 2; j++) {
      for (let k = 0; k < 2; k++) {
        z[i][j] = (z[i][j] + x[i][k] * y[k][j]) % MOD;
      }
    }
  }
  return z;
}

function countTilings(n) {
  // The part joined so far. No columns yet: joining this to a block changes nothing.
  let joined = [[1n, 0n], [0n, 1n]];
  // The next block, one column wide. It doubles in width on every pass.
  let block = [[1n, 1n], [1n, 0n]];
  let k = BigInt(n);
  while (k > 0n) {
    if (k & 1n) {
      joined = multiply(joined, block);
    }
    block = multiply(block, block);
    k >>= 1n;
  }
  return Number(joined[0][0]);
}
