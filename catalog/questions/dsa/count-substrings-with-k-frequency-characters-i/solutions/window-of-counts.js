/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function numberOfSubstrings(s, k) {
  const n = s.length;
  // counts holds the copies of each letter in the window, s[left] up to s[right - 1].
  const counts = new Array(26).fill(0);
  let right = 0;
  let total = 0;
  for (let left = 0; left < n; left++) {
    let most = Math.max(...counts);
    while (right < n && most < k) {
      counts[s.charCodeAt(right) - 97]++;
      right++;
      most = Math.max(...counts);
    }
    if (most >= k) {
      // firstEnd is the first end that works, so every end from there on works too.
      const firstEnd = right - 1;
      const ends = n - firstEnd;
      total += ends;
    }
    counts[s.charCodeAt(left) - 97]--;
  }
  return total;
}
