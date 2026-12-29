const MOD = 1000000007n;

function numberOfWays(n, x, y) {
  // stirling[k]: ways to split the performers so far into exactly k non-empty bands.
  const stirling = new Array(n + 1).fill(0n);
  stirling[0] = 1n;
  for (let i = 1; i <= n; i++) {
    // Descending k keeps stirling[k - 1] at its value from before this performer.
    for (let k = i; k >= 1; k--) {
      const same = stirling[k]; // already k bands: join any one of them
      const fewer = stirling[k - 1]; // one band short: start a new one
      const joined = same * BigInt(k);
      const splits = (joined + fewer) % MOD;
      stirling[k] = splits;
    }
    stirling[0] = 0n;
  }

  let total = 0n;
  let arrangements = 1n; // x * (x - 1) * ... : give each band its own stage, in order
  let scores = 1n; // y to the power bands
  for (let bands = 1; bands <= Math.min(n, x); bands++) {
    const free = BigInt(x - bands + 1); // stages the earlier bands left
    arrangements = (arrangements * free) % MOD;
    scores = (scores * BigInt(y)) % MOD;
    const events = (((stirling[bands] * arrangements) % MOD) * scores) % MOD;
    total = (total + events) % MOD;
  }
  return Number(total);
}
