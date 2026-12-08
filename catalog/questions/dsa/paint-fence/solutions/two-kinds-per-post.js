function countFenceWays(n, k) {
  if (n === 1) return k;
  // same: fences whose last two posts match. diff: fences whose last two posts differ.
  let same = k, diff = k * (k - 1);
  for (let i = 0; i < n - 2; i++) {
    [same, diff] = [diff, (same + diff) * (k - 1)];
  }
  return same + diff;
}
