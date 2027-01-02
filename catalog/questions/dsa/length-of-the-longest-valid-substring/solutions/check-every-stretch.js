function longestValidSubstring(word, forbidden) {
  const n = word.length;
  let best = 0;
  for (let start = 0; start < n; start++) {
    let stop = start;
    // Once a forbidden string fits, every longer stretch from this start contains it too.
    while (stop < n && !forbidden.some((piece) => word.slice(start, stop + 1).includes(piece))) {
      stop++;
    }
    const length = stop - start;
    best = Math.max(best, length);
  }
  return best;
}
