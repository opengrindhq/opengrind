function findAnagrams(s, p) {
  const size = p.length, n = s.length;
  const result = [];
  if (size > n) return result;
  const need = new Array(26).fill(0); // how many of each letter p has
  const have = new Array(26).fill(0); // how many of each letter the stretch has
  for (const ch of p) need[ch.charCodeAt(0) - 97]++;
  for (let end = 0; end < n; end++) {
    const start = Math.max(0, end - size + 1);
    const length = end - start + 1; // shorter than size until the first stretch is full
    const entering = s.charCodeAt(end) - 97;
    have[entering]++;
    if (end >= size) {
      const leaving = s.charCodeAt(end - size) - 97;
      have[leaving]--;
    }
    if (length === size && have.every((count, letter) => count === need[letter])) result.push(start);
  }
  return result;
}
