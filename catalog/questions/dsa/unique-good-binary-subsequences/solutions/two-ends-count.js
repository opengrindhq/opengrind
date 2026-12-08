function countGoodSubsequences(binary) {
  const MOD = 1000000007;
  const ends = [0, 0];
  let hasZero = false;
  for (const ch of binary) {
    const bit = ch === "1" ? 1 : 0;
    if (bit === 0) hasZero = true;
    const total = (ends[0] + ends[1]) % MOD;
    ends[bit] = (total + bit) % MOD;
  }
  return (ends[0] + ends[1] + (hasZero ? 1 : 0)) % MOD;
}
