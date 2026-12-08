const MOD = 1000000007n;

function powMod(base, exp) {
  let result = 1n;
  base %= MOD;
  while (exp > 0n) {
    if (exp & 1n) result = (result * base) % MOD;
    base = (base * base) % MOD;
    exp >>= 1n;
  }
  return result;
}

// C(top, e) modulo MOD, for a small e.
function choose(top, e) {
  let num = 1n;
  let den = 1n;
  for (let i = 1; i <= e; i++) {
    num = (num * BigInt(top - e + i)) % MOD;
    den = (den * BigInt(i)) % MOD;
  }
  return (num * powMod(den, MOD - 2n)) % MOD;
}

function waysToFillArray(queries) {
  const answers = [];
  for (const [n, k] of queries) {
    let ways = 1n;
    let rest = k;
    for (let p = 2; p * p <= rest; p++) {
      let e = 0;
      while (rest % p === 0) {
        rest /= p;
        e++;
      }
      if (e > 0) ways = (ways * choose(n + e - 1, e)) % MOD;
    }
    if (rest > 1) ways = (ways * BigInt(n)) % MOD;
    answers.push(Number(ways));
  }
  return answers;
}
