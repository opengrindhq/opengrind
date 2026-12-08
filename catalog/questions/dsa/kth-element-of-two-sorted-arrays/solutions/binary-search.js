function kthElement(a, b, k) {
  if (a.length > b.length) [a, b] = [b, a];
  const m = a.length, n = b.length;
  let low = Math.max(0, k - n), high = Math.min(k, m);
  while (low < high) {
    const i = Math.floor((low + high) / 2);
    if (a[i] < b[k - i - 1]) low = i + 1;
    else high = i;
  }
  const i = low, j = k - i;
  let best = -1;
  if (i > 0) best = a[i - 1];
  if (j > 0) best = Math.max(best, b[j - 1]);
  return best;
}
