function numSub(s) {
  const MOD = 1000000007;
  const n = s.length;
  let total = 0;
  for (let start = 0; start < n; start++) {
    let found = 0;
    let end = start;
    while (end < n && s[end] === "1") {
      found++;
      end++;
    }
    total += found;
  }
  return total % MOD;
}
