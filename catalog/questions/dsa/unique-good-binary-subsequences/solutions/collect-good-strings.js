function countGoodSubsequences(binary) {
  const MOD = 1000000007;
  const seen = new Set(); // different good strings that start with 1
  let loneZero = 0; // becomes 1 once a 0 is read: the single string 0 is good too
  for (const ch of binary) {
    if (ch === "0") loneZero = 1;
    const made = new Set();
    for (const s of seen) made.add(s + ch);
    if (ch === "1") made.add(ch); // only a 1 can start a new string
    for (const s of made) seen.add(s); // a set keeps one copy of a string made twice
  }
  return (seen.size + loneZero) % MOD;
}
