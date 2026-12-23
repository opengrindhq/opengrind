function candy(ratings) {
  const n = ratings.length;
  const c = new Array(n).fill(1);
  let changed = true;
  while (changed) {
    changed = false;
    for (let i = 0; i < n; i++) {
      if (i > 0 && ratings[i] > ratings[i - 1] && c[i] <= c[i - 1]) {
        c[i] = c[i - 1] + 1;
        changed = true;
      }
      if (i < n - 1 && ratings[i] > ratings[i + 1] && c[i] <= c[i + 1]) {
        c[i] = c[i + 1] + 1;
        changed = true;
      }
    }
  }
  let total = 0;
  for (const count of c) total += count;
  return total;
}
