function longestBeautifulSubstring(word) {
  const n = word.length;
  let best = 0;
  for (let start = 0; start < n; start++) {
    const found = new Set();
    for (let end = start; end < n; end++) {
      if (end > start && word[end] < word[end - 1]) break;  // the letters went backwards
      found.add(word[end]);
      const length = end - start + 1;
      if (found.size === 5) best = Math.max(best, length);
    }
  }
  return best;
}
