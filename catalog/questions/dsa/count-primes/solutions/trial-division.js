function countPrimes(n) {
  let count = 0;
  for (let k = 2; k < n; k++) {
    let divisor = 0;
    for (let d = 2; d * d <= k; d++) {
      if (k % d === 0) {
        divisor = d;
        break;
      }
    }
    if (divisor === 0) count++;
  }
  return count;
}
