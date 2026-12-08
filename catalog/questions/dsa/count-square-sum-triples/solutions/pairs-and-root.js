function countTriples(n) {
  let count = 0;
  for (let a = 1; a <= n; a++) {
    for (let b = 1; b <= n; b++) {
      const total = a * a + b * b;
      const c = Math.floor(Math.sqrt(total));
      if (c <= n && c * c === total) count++;
    }
  }
  return count;
}
