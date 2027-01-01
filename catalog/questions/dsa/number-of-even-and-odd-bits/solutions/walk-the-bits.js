function evenOddBit(n) {
  let even = 0;
  let odd = 0;
  for (let position = 0; n > 0; position++, n >>= 1) {
    const bit = n & 1;
    if (bit === 1) {
      if (position % 2 === 0) even++;
      else odd++;
    }
  }
  return [even, odd];
}
