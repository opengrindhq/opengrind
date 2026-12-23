function kthElement(a, b, k) {
  if (a.length > b.length) [a, b] = [b, a];
  const m = a.length, n = b.length;
  // a gives at least what b can't, and at most all it has or all k.
  let low = Math.max(0, k - n), high = Math.min(k, m);
  let i, j, nextA, lastB;
  while (low < high) {
    i = Math.floor((low + high) / 2);
    j = k - i;
    nextA = a[i];
    lastB = b[j - 1];
    if (nextA < lastB) low = i + 1; // a smaller value was left behind in a: i is too few
    else high = i; // i is enough, so more is never needed
  }
  i = low;
  j = k - i;
  const lastA = i > 0 ? a[i - 1] : -1; // below every value: nothing taken here
  lastB = j > 0 ? b[j - 1] : -1;
  const best = Math.max(lastA, lastB);
  return best;
}
