function valueAfterKSeconds(n, k) {
  const MOD = 1000000007n;
  // Inverse-style power modulo MOD, by fast exponentiation with BigInt so products stay exact.
  const power = (base, exponent) => {
    let out = 1n;
    let b = base % MOD;
    let e = exponent;
    while (e > 0n) {
      if (e & 1n) out = (out * b) % MOD;
      b = (b * b) % MOD;
      e >>= 1n;
    }
    return out;
  };
  let result = 1n;
  for (let i = 1; i <= k; i++) {
    const factor = BigInt(n - 1 + i);
    const inverse = power(BigInt(i), MOD - 2n);
    result = ((result * factor) % MOD * inverse) % MOD;
  }
  return Number(result);
}
