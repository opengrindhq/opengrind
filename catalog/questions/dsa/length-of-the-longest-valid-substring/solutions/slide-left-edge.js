function longestValidSubstring(word, forbidden) {
  const banned = new Set(forbidden);
  const longestPiece = forbidden.reduce((longest, piece) => Math.max(longest, piece.length), 0);
  let start = 0;
  let best = 0;
  for (let end = 0; end < word.length; end++) {
    for (let size = 1; size <= Math.min(longestPiece, end + 1); size++) {
      if (banned.has(word.slice(end - size + 1, end + 1))) {
        start = Math.max(start, end - size + 2);
      }
    }
    best = Math.max(best, end - start + 1);
  }
  return best;
}
