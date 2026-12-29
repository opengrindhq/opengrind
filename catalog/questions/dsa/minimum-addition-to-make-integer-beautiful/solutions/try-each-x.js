function makeIntegerBeautiful(n, target) {
  let x = 0;
  while (true) {
    const m = n + x;
    const digits = String(m);
    let digitSum = 0;
    for (const d of digits) digitSum += Number(d);
    if (digitSum <= target) return x;
    x++;
  }
}
