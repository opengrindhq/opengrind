function checkPerfectNumber(num) {
  let total = 0;
  for (let d = 1; d < num; d++) {
    const remainder = num % d;
    if (remainder === 0) total += d;
  }
  return total === num;
}
