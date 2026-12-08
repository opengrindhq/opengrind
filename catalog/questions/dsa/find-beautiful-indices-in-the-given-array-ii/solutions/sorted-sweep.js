function beautifulIndices(s, a, b, k) {
  const startsA = findAll(s, a);
  const startsB = findAll(s, b);
  const result = [];
  let lo = 0;
  for (const i of startsA) {
    while (lo < startsB.length && startsB[lo] < i - k) lo++;
    if (lo < startsB.length && startsB[lo] <= i + k) result.push(i);
  }
  return result;
}

function findAll(text, pat) {
  const m = pat.length;
  const pi = new Array(m).fill(0);
  let k = 0;
  for (let q = 1; q < m; q++) {
    while (k > 0 && pat[q] !== pat[k]) k = pi[k - 1];
    if (pat[q] === pat[k]) k++;
    pi[q] = k;
  }
  const found = [];
  k = 0;
  for (let pos = 0; pos < text.length; pos++) {
    while (k > 0 && text[pos] !== pat[k]) k = pi[k - 1];
    if (text[pos] === pat[k]) k++;
    if (k === m) {
      found.push(pos - m + 1);
      k = pi[k - 1];
    }
  }
  return found;
}
