function countDigitOne(n) {
  let total = 0;
  for (let place = 1; place <= n; place *= 10) {
    const high = Math.floor(n / (place * 10)); // the digits above this column
    const digit = Math.floor(n / place) % 10; // the digit in this column
    const low = n % place; // the digits below this column
    total += high * place;
    if (digit > 1) {
      total += place;
    } else if (digit === 1) {
      total += low + 1;
    }
  }
  return total;
}
