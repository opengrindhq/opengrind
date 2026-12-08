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

  const K = k - r;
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

  const Q = new Array(K).fill(0);
  Q[0] = 1;
  for (const length of runs) {
    if (length >= K) continue;
    for (let j = K - 1; j >= length; j--) Q[j] = (((Q[j] - Q[j - length]) % P) + P) % P;
  }

  let shortSum = 0n;
  for (let j = 0; j < K; j++) {
    const m = K - 1 - j + r;
    const c = (((fact[m] * inv[r]) % MOD) * inv[m - r]) % MOD;
    shortSum = (shortSum + BigInt(Q[j]) * c) % MOD;
  }
  return Number((((total - shortSum) % MOD) + MOD) % MOD);
}
