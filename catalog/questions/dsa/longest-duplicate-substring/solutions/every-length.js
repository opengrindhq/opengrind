function longestDupSubstring(s) {
  const n = s.length;
  for (let length = n - 1; length > 0; length--) {
    const seen = new Set();
    for (let start = 0; start <= n - length; start++) {
      const piece = s.slice(start, start + length);
      if (seen.has(piece)) return piece;
      seen.add(piece);
    }
  }
  return "";
}
