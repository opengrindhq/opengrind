function longestNiceSubstring(s) {
  let best = "";
  for (let i = 0; i < s.length; i++) {
    for (let j = i + 1; j <= s.length; j++) {
      const part = s.slice(i, j);
      const letters = new Set(part);
      if (part.length > best.length && isNice(part, letters)) {
        best = part;
      }
    }
  }
  return best;
}

function isNice(part, letters) {
  for (const ch of part) {
    const other = ch === ch.toLowerCase() ? ch.toUpperCase() : ch.toLowerCase();
    if (!letters.has(other)) return false;
  }
  return true;
}
