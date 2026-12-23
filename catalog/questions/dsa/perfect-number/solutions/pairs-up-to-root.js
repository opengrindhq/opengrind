function checkPerfectNumber(num) {
  if (num < 2) return false;
  let total = 1;
  for (let d = 2; d * d <= num; d++) {
    const remainder = num % d;
    const other = Math.floor(num / d);
    if (remainder === 0) {
      total += d;
      if (other !== d) total += other;
    }
  }
  return total === num;
}
