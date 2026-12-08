function longestNiceSubstring(s) {
  const letters = new Set(s);
  for (let i = 0; i < s.length; i++) {
    const c = s[i];
    const other = c === c.toLowerCase() ? c.toUpperCase() : c.toLowerCase();
    if (!letters.has(other)) {
      const left = longestNiceSubstring(s.slice(0, i));
      const right = longestNiceSubstring(s.slice(i + 1));
      return right.length > left.length ? right : left;
    }
  }
  return s;
}
