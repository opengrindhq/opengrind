function baseNeg2(n) {
  if (n === 0) return "0";
  const digits = [];
  while (n !== 0) {
    const bit = n & 1;
    digits.push(bit);
    n = (n - bit) / -2;
  }
  return digits.reverse().join("");
}
