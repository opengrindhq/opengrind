function makeIntegerBeautiful(n, target) {
  for (let p = 1; ; p *= 10) {
    // Smallest multiple of p that is at least n.
    const m = Math.floor((n + p - 1) / p) * p;
    let digits = 0;
    for (let v = m; v > 0; v = Math.floor(v / 10)) digits += v % 10;
    if (digits <= target) return m - n;
  }
}
