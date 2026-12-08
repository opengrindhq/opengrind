function longestPalindrome(words) {
  const counts = new Map();
  for (const w of words) {
    counts.set(w, (counts.get(w) || 0) + 1);
  }
  let total = 0;
  let hasMiddle = false;
  for (const [w, c] of counts) {
    const r = w.split("").reverse().join("");
    if (w === r) {
      total += Math.floor(c / 2) * 4;
      if (c % 2 === 1) {
        hasMiddle = true;
      }
    } else if (w < r) {
      total += Math.min(c, counts.get(r) || 0) * 4;
    }
  }
  return total + (hasMiddle ? 2 : 0);
}
