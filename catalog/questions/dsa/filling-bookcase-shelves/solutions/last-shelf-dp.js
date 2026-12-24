function minHeightShelves(books, shelfWidth) {
  const n = books.length;
  const best = new Array(n + 1).fill(Infinity); // best[i]: the lowest total height for the first i books
  best[0] = 0;

  for (let i = 1; i <= n; i++) {
    let width = 0;
    let tallest = 0;
    // The last shelf ends with book i - 1. Move its first book back one at a time.
    for (let start = i - 1; start >= 0; start--) {
      width += books[start][0];
      if (width > shelfWidth) break; // an earlier first book only makes the shelf wider
      tallest = Math.max(tallest, books[start][1]);
      const before = best[start];
      const total = before + tallest;
      best[i] = Math.min(best[i], total);
    }
  }

  return best[n];
}
