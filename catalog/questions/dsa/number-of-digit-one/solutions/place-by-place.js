function countDigitOne(n) {
  let total = 0;
  let place = 1;
  while (place <= n) {
    const cycle = place * 10; // this place runs through 0 to 9 once per cycle
    const high = Math.floor(n / cycle); // the digits above this place: complete rounds
    const digit = Math.floor(n / place) % 10; // the digit in this place
    const low = n % place; // the digits below this place
    const full = high * place;
    let last = 0;
    if (digit > 1) {
      last = place;
    } else if (digit === 1) {
      last = low + 1;
    }
    total += full + last;
    place = cycle;
  }
  return total;
}
