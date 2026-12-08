function commonFactors(a, b) {
  let count = 0;
  for (let x = 1; x <= Math.min(a, b); x++) {
    if (a % x === 0 && b % x === 0) count++;
  }
  return count;
}
