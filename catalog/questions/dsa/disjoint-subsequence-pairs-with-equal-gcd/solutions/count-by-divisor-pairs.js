function subsequencePairCount(nums) {
  const MOD = 1000000007n;
  const n = nums.length;
  const top = Math.max(...nums);
  const freq = new Array(top + 1).fill(0);
  for (const x of nums) freq[x]++;
  // multiples[d] is how many positions hold a multiple of d.
  const multiples = new Array(top + 1).fill(0);
  for (let d = 1; d <= top; d++) {
    for (let m = d; m <= top; m += d) multiples[d] += freq[m];
  }
  const pow2 = [1n];
  const pow3 = [1n];
  for (let i = 1; i <= n; i++) {
    pow2.push((pow2[i - 1] * 2n) % MOD);
    pow3.push((pow3[i - 1] * 3n) % MOD);
  }
  // Mobius values up to top, from the divisor-sum identity.
  const mu = new Array(top + 1).fill(0);
  mu[1] = 1;
  for (let i = 1; i <= top; i++) {
    for (let j = 2 * i; j <= top; j += i) mu[j] -= mu[i];
  }
  const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
  const pairs = (a, b) => {
    const ca = multiples[a];
    const cb = multiples[b];
    const l = (a / gcd(a, b)) * b;
    const both = l <= top ? multiples[l] : 0;
    const ways = (((pow3[both] * pow2[ca - both]) % MOD) * pow2[cb - both]) % MOD;
    return (((ways - pow2[ca] - pow2[cb] + 1n) % MOD) + MOD) % MOD;
  };

  let total = 0n;
  for (let g = 1; g <= top; g++) {
    const lim = Math.floor(top / g);
    for (let k = 1; k <= lim; k++) {
      if (mu[k] === 0) continue;
      for (let l = 1; l <= lim; l++) {
        if (mu[l] === 0) continue;
        const a = g * k;
        const b = g * l;
        const sign = BigInt(mu[k] * mu[l]);
        const part = pairs(a, b);
        total = (total + sign * part + MOD) % MOD;
      }
    }
  }
  return Number(total);
}
