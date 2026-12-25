function diStringMatch(s) {
  const n = s.length;
  const perm = Array.from({ length: n + 1 }, (_, k) => k);
  do {
    let i = 0; // the first letter this order breaks
    while (i < n && (perm[i] < perm[i + 1]) === (s[i] === "I")) i++;
    if (i === n) return perm;
  } while (nextOrder(perm));
  return [];
}

// Changes perm to the next order in dictionary order. False when there is none.
function nextOrder(perm) {
  let a = perm.length - 2;
  while (a >= 0 && perm[a] > perm[a + 1]) a--;
  if (a < 0) return false;
  let b = perm.length - 1;
  while (perm[b] < perm[a]) b--;
  [perm[a], perm[b]] = [perm[b], perm[a]];
  for (let lo = a + 1, hi = perm.length - 1; lo < hi; lo++, hi--) {
    [perm[lo], perm[hi]] = [perm[hi], perm[lo]];
  }
  return true;
}
