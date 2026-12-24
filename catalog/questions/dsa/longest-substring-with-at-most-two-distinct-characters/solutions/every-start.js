function longestTwoDistinct(s) {
  let best = 0;
  for (let start = 0; start < s.length; start++) {
    const seen = new Set();
    let length = 0;
    for (let end = start; end < s.length; end++) {
      const ch = s[end];
      seen.add(ch);
      if (seen.size > 2) break;
      length = end - start + 1;
    }
    best = Math.max(best, length);
  }
  return best;
}
