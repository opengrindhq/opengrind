function rangeAddQueries(n, queries) {
  const mat = Array.from({ length: n }, () => new Array(n).fill(0));
  for (const [r1, c1, r2, c2] of queries) {
    for (let r = r1; r <= r2; r++) {
      for (let c = c1; c <= c2; c++) {
        mat[r][c] += 1;
      }
    }
  }
  return mat;
}
