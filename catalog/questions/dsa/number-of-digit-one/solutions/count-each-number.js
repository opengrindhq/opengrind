function countDigitOne(n) {
  let total = 0;
  for (let i = 0; i <= n; i++) {
    let ones = 0; // how many 1s are written in this number
    for (const ch of String(i)) {
      if (ch === "1") ones++;
    }
    total += ones;
  }
  return total;
}
