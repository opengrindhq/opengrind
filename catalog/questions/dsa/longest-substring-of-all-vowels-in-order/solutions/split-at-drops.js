function longestBeautifulSubstring(word) {
  const n = word.length;
  let best = 0, start = 0;
  for (let end = 1; end <= n; end++) {
    const before = word[end - 1];
    if (end === n || word[end] < before) {
      // The letters from start to end - 1 never go backwards, so only the five vowels are left to check.
      const length = end - start;
      const vowels = new Set(word.slice(start, end)).size;
      if (vowels === 5) best = Math.max(best, length);
      start = end;
    }
  }
  return best;
}
