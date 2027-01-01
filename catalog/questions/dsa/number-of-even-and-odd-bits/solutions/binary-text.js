function evenOddBit(n) {
  const digits = n.toString(2);
  let even = 0;
  let odd = 0;
  for (let index = 0; index < digits.length; index++) {
    const position = digits.length - 1 - index;
    if (digits[index] === "1") {
      if (position % 2 === 0) even++;
      else odd++;
    }
  }
  return [even, odd];
}
