const MOD = 1000000007n;

// Products of two values near the modulus do not fit in a JavaScript number, so this uses BigInt throughout.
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
  let result = [[1n, 0n], [0n, 1n]];
  let base = [[1n, 1n], [1n, 0n]];
  let k = BigInt(n);
  while (k > 0n) {
    if (k & 1n) {
      result = multiply(result, base);
    }
    base = multiply(base, base);
    k >>= 1n;
  }
  return Number(result[0][0]);
}
