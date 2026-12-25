function longestNiceSubstring(s) {
  const letters = new Set(s);
  for (let i = 0; i < s.length; i++) {
    const ch = s[i];
    const other = ch === ch.toLowerCase() ? ch.toUpperCase() : ch.toLowerCase();
    const lone = !letters.has(other);
    if (lone) {
      // No nice substring can contain this letter, so solve each side on its own.
      const left = longestNiceSubstring(s.slice(0, i));
      const right = longestNiceSubstring(s.slice(i + 1));
      return right.length > left.length ? right : left;
    }
  }
  return s;
}
