function minHeightShelves(books, shelfWidth) {
  const n = books.length;
  const dp = new Array(n + 1).fill(Infinity);
  dp[0] = 0;

  for (let i = 1; i <= n; i++) {
    let width = 0;
    let maxH = 0;
    for (let j = i - 1; j >= 0; j--) {
      width += books[j][0];
      if (width > shelfWidth) break;
      maxH = Math.max(maxH, books[j][1]);
      dp[i] = Math.min(dp[i], dp[j] + maxH);
    }
  }

  return dp[n];
}
