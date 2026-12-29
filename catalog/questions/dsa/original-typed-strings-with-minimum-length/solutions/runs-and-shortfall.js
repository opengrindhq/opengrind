function possibleStringCount(word, k) {
  const MOD = 1000000007n;
  const P = 1000000007;
  const runs = [];
  for (let i = 0; i < word.length; ) {
    let j = i;
    while (j < word.length && word[j] === word[i]) j++;
    runs.push(j - i);
    i = j;
  }
  let total = 1n;
  for (const length of runs) total = (total * BigInt(length)) % MOD;
  const r = runs.length;
  // Every run keeps at least one letter, so with k or more runs no text is too short.
  if (r >= k) return Number(total);

  // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
  const need = k - r;
  const top = k + r + 2;
  const power = (base, exp) => {
    let result = 1n;
    base %= MOD;
    while (exp > 0n) {
      if (exp & 1n) result = (result * base) % MOD;
      base = (base * base) % MOD;
      exp >>= 1n;
    }
    return result;
  };
  const fact = [1n];
  for (let i = 1; i <= top; i++) fact.push((fact[i - 1] * BigInt(i)) % MOD);
  const inv = new Array(top + 1);
  inv[top] = power(fact[top], MOD - 2n);
  for (let i = top; i > 0; i--) inv[i - 1] = (inv[i] * BigInt(i)) % MOD;

  // Pretend a run can give any number of extra letters. Going past a run's limit takes `length` extra letters.
  // forced[j] is the ways to push some runs past their limit with j extra letters: taken off for an odd number of runs.
  const forced = new Array(need).fill(0);
  forced[0] = 1;
  for (const length of runs) {
    if (length >= need) continue;
    const moved = new Array(need).fill(0);
    for (let j = length; j < need; j++) moved[j] = forced[j - length];
    for (let j = 0; j < need; j++) forced[j] = (forced[j] - moved[j] + P) % P;
  }

  let short = 0n;
  for (let j = 0; j < need; j++) {
    // Up to `spare` extra letters are left to spread over the r runs, with no limit.
    const spare = need - 1 - j;
    const spread = (((fact[spare + r] * inv[r]) % MOD) * inv[spare]) % MOD;
    short = (short + BigInt(forced[j]) * spread) % MOD;
  }
  return Number((((total - short) % MOD) + MOD) % MOD);
}
