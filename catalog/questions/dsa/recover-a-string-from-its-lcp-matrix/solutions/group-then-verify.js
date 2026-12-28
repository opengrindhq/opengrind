function findTheString(lcp) {
  const n = lcp.length;
  const word = new Array(n).fill("?");
  let letters = 0;
  // A position without a letter gets the smallest unused one, and so does every position that must match it.
  for (let i = 0; i < n; i++) {
    if (word[i] !== "?") continue;
    if (letters === 26) return "";
    const letter = String.fromCharCode(97 + letters);
    letters++;
    word[i] = letter;
    for (let j = i + 1; j < n; j++) {
      if (word[j] === "?" && lcp[i][j] > 0) word[j] = letter;
    }
  }
  // Rebuild the table from this word, last row first, and compare every row with the input.
  let below = new Array(n + 1).fill(0);
  for (let r = n - 1; r >= 0; r--) {
    const row = new Array(n + 1).fill(0);
    for (let c = n - 1; c >= 0; c--) {
      if (word[r] === word[c]) {
        const after = below[c + 1];
        const shared = after + 1;
        row[c] = shared;
      }
    }
    for (let c = 0; c < n; c++) {
      if (row[c] !== lcp[r][c]) return "";
    }
    below = row;
  }
  return word.join("");
}
