const MOD = 1000000007n;

function numberOfWays(n, x, y) {
  // stirling[k]: ways to split the performers so far into exactly k non-empty bands.
  const stirling = new Array(n + 1).fill(0n);
  stirling[0] = 1n;
  for (let i = 1; i <= n; i++) {
    // Descending k keeps stirling[k - 1] at its value from before this performer.
    for (let k = i; k >= 1; k--) {
      stirling[k] = (BigInt(k) * stirling[k] + stirling[k - 1]) % MOD;
    }
    stirling[0] = 0n;
  }

  let total = 0n;
  let arrangements = 1n;
  let scores = 1n;
  for (let k = 1; k <= Math.min(n, x); k++) {
    arrangements = (arrangements * BigInt(x - k + 1)) % MOD;
    scores = (scores * BigInt(y)) % MOD;
    total = (total + ((stirling[k] * arrangements) % MOD) * scores) % MOD;
  }
  return Number(total);
}
