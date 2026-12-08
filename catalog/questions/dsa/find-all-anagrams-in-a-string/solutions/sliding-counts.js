function findAnagrams(s, p) {
  const m = p.length, n = s.length;
  const result = [];
  if (m > n) return result;
  const need = new Array(26).fill(0);
  const have = new Array(26).fill(0);
  for (const ch of p) need[ch.charCodeAt(0) - 97]++;
  for (let i = 0; i < n; i++) {
    have[s.charCodeAt(i) - 97]++;
    if (i >= m) have[s.charCodeAt(i - m) - 97]--;
    if (i >= m - 1 && have.every((v, k) => v === need[k])) {
      result.push(i - m + 1);
    }
  }
  return result;
}
