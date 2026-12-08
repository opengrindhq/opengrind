function numSub(s) {
  const MOD = 1000000007;
  let run = 0;
  let total = 0;
  for (const ch of s) {
    run = ch === "1" ? run + 1 : 0;
    total += run;
  }
  return total % MOD;
}
