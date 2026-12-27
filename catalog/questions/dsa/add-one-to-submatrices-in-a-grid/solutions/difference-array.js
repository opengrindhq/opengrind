function rangeAddQueries(n, queries) {
  // diff holds four marks for each rectangle, with a spare row and column for the marks past the edge.
  const diff = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
  for (const [r1, c1, r2, c2] of queries) {
    diff[r1][c1] += 1;
    diff[r1][c2 + 1] -= 1;
    diff[r2 + 1][c1] -= 1;
    diff[r2 + 1][c2 + 1] += 1;
  }
  // Turn the marks into counts: a cell's count is its own mark plus every mark above it, left of it, or both.
  for (let r = 0; r <= n; r++) {
    for (let c = 0; c <= n; c++) {
      if (r) {
        diff[r][c] += diff[r - 1][c];
      }
      if (c) {
        diff[r][c] += diff[r][c - 1];
      }
      if (r && c) {
        // The count above and the count on the left both hold this one, so take it off once.
        diff[r][c] -= diff[r - 1][c - 1];
      }
    }
  }
  return diff.slice(0, n).map((row) => row.slice(0, n));
}
