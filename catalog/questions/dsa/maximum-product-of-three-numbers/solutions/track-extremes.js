function maximumProduct(nums) {
  let t1 = -Infinity, t2 = -Infinity, t3 = -Infinity;
  let m1 = Infinity, m2 = Infinity;
  for (const x of nums) {
    if (x > t1) { t3 = t2; t2 = t1; t1 = x; }
    else if (x > t2) { t3 = t2; t2 = x; }
    else if (x > t3) { t3 = x; }
    if (x < m1) { m2 = m1; m1 = x; }
    else if (x < m2) { m2 = x; }
  }
  return Math.max(t1 * t2 * t3, m1 * m2 * t1);
}
