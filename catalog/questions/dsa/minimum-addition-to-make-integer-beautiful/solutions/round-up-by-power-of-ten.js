function makeIntegerBeautiful(n, target) {
  let p = 1;
  while (true) {
    // Smallest multiple of p that is at least n. When p is 1, that is n itself.
    const m = Math.floor((n + p - 1) / p) * p;
    const digits = String(m);
    let digitSum = 0;
    for (const d of digits) digitSum += Number(d);
    if (digitSum <= target) return m - n;
    // Every number skipped on the way to the next m has a digit sum at least this big.
    p *= 10;
  }
}
