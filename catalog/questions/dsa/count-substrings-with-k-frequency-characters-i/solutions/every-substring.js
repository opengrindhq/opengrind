/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function numberOfSubstrings(s, k) {
  const n = s.length;
  let total = 0;
  for (let start = 0; start < n; start++) {
    let found = 0;
    for (let end = start; end < n; end++) {
      // Count the letters of s[start..end] from scratch.
      const counts = new Array(26).fill(0);
      for (let i = start; i <= end; i++) {
        counts[s.charCodeAt(i) - 97]++;
      }
      if (Math.max(...counts) >= k) {
        found++;
      }
    }
    total += found;
  }
  return total;
}
