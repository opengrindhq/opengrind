function rangeAddQueries(n, queries) {
  const diff = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
  for (const [r1, c1, r2, c2] of queries) {
    diff[r1][c1] += 1;
    diff[r1][c2 + 1] -= 1;
    diff[r2 + 1][c1] -= 1;
    diff[r2 + 1][c2 + 1] += 1;
  }
  for (let r = 0; r <= n; r++) {
    for (let c = 0; c <= n; c++) {
      if (r) {
        diff[r][c] += diff[r - 1][c];
      }
      if (c) {
        diff[r][c] += diff[r][c - 1];
      }
      if (r && c) {
        diff[r][c] -= diff[r - 1][c - 1];
      }
    }
  }
  return diff.slice(0, n).map((row) => row.slice(0, n));
}
