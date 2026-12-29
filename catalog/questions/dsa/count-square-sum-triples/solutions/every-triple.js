function countTriples(n) {
  let count = 0;
  for (let a = 1; a <= n; a++) {
    for (let b = 1; b <= n; b++) {
      const total = a * a + b * b;
      for (let c = 1; c <= n; c++) {
        if (c * c === total) count++;
      }
    }
  }
  return count;
}
