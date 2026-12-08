function numberOfSubstrings(s, k) {
  const n = s.length;
  // counts[c] is how often letter c appears in the window [left, right).
  const counts = new Array(26).fill(0);
  const maxCount = () => Math.max(...counts);
  let right = 0;
  let total = 0;
  for (let left = 0; left < n; left++) {
    while (right < n && maxCount() < k) {
      counts[s.charCodeAt(right) - 97]++;
      right++;
    }
    if (maxCount() >= k) {
      // The window [left, right - 1] qualifies, so every substring from left ending at or after it does too.
      total += n - right + 1;
    }
    counts[s.charCodeAt(left) - 97]--;
  }
  return total;
}
