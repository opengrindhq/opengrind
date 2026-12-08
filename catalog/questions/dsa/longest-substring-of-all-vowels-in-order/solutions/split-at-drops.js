function longestBeautifulSubstring(word) {
  let best = 0, start = 0;
  for (let end = 1; end <= word.length; end++) {
    if (end === word.length || word[end] < word[end - 1]) {
      if (new Set(word.slice(start, end)).size === 5) best = Math.max(best, end - start);
      start = end;
    }
  }
  return best;
}
