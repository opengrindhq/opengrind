function countGoodSubsequences(binary) {
  const MOD = 1000000007;
  // ends[b]: different good strings that start with 1 and end in bit b.
  const ends = [0, 0];
  let loneZero = 0; // becomes 1 once a 0 is read: the single string 0 is good too
  for (const ch of binary) {
    const bit = ch === "1" ? 1 : 0;
    if (bit === 0) loneZero = 1;
    const total = (ends[0] + ends[1]) % MOD;
    // Every string so far gains this bit, and a 1 is also a string by itself.
    // The old strings ending in this bit are among them, so the old count is replaced.
    ends[bit] = (total + bit) % MOD;
  }
  return (ends[0] + ends[1] + loneZero) % MOD;
}
