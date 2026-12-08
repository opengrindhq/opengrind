function getSmallestString(s) {
  const digits = s.split("");
  for (let i = 0; i + 1 < digits.length; i++) {
    const left = Number(digits[i]);
    const right = Number(digits[i + 1]);
    if (left > right && (left - right) % 2 === 0) {
      [digits[i], digits[i + 1]] = [digits[i + 1], digits[i]];
      break;
    }
  }
  return digits.join("");
}
