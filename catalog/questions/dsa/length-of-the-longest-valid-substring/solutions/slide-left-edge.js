function longestValidSubstring(word, forbidden) {
  const banned = new Set(forbidden);
  const longestPiece = forbidden.reduce((longest, text) => Math.max(longest, text.length), 0);
  let start = 0; // the stretch runs from start to the current letter
  let best = 0;
  for (let end = 0; end < word.length; end++) {
    let hit = -1; // where a forbidden string that ends here begins: the last such place, or -1 for none
    for (let size = 1; size <= Math.min(longestPiece, end + 1); size++) {
      const first = end - size + 1;
      const piece = word.slice(first, end + 1);
      if (banned.has(piece)) {
        hit = Math.max(hit, first);
      }
    }
    start = Math.max(start, hit + 1);
    const length = end - start + 1;
    best = Math.max(best, length);
  }
  return best;
}
