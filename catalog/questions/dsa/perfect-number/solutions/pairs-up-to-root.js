function checkPerfectNumber(num) {
  if (num < 2) return false;
  let total = 1;
  for (let d = 2; d * d <= num; d++) {
    if (num % d === 0) {
      total += d;
      const other = num / d;
      if (other !== d) total += other;
    }
  }
  return total === num;
}
