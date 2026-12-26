function isThree(n) {
  let count = 0;
  for (let d = 1; d <= n; d++) {
    const remainder = n % d;
    if (remainder === 0) count++;
  }
  return count === 3;
}
