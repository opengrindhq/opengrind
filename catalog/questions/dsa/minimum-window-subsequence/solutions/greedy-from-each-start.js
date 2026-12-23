function minWindowSubsequence(s1, s2) {
  const n = s1.length;
  const m = s2.length;
  // Length and start of the best piece, or -1 if none yet.
  let shortest = -1;
  let begin = -1;
  for (let start = 0; start < n; start++) {
    if (s1[start] !== s2[0]) continue;
    let j = 0; // how many letters of s2 are matched
    for (let k = start; k < n; k++) {
      if (s1[k] !== s2[j]) continue;
      j++;
      if (j === m) {
        const length = k - start + 1;
        // Starts only move right, so on a tie the piece we have is the leftmost.
        if (shortest < 0 || length < shortest) {
          shortest = length;
          begin = start;
        }
        break;
      }
    }
  }
  return shortest < 0 ? "" : s1.substring(begin, begin + shortest);
}
