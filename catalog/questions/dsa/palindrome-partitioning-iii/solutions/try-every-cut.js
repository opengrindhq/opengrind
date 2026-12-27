function palindromePartition(s, k) {
  const n = s.length;

  // Letters to change to make this piece a palindrome: one for each mirror pair that differs.
  function changes(piece) {
    let count = 0;
    let i = 0;
    let j = piece.length - 1;
    while (i < j) {
      if (piece[i] !== piece[j]) count += 1;
      i += 1;
      j -= 1;
    }
    return count;
  }

  // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
  function fewest(start, pieces) {
    if (pieces === 1) return changes(s.slice(start));
    let best = Infinity;
    for (let end = start + 1; end <= n - pieces + 1; end++) {
      const piece = s.slice(start, end);
      const price = changes(piece);
      const rest = fewest(end, pieces - 1);
      const total = price + rest;
      best = Math.min(best, total);
    }
    return best;
  }

  return fewest(0, k);
}
