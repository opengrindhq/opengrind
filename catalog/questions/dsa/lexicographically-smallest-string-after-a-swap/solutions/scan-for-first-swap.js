function getSmallestString(s) {
  const digits = s.split("");
  for (let i = 0; i + 1 < digits.length; i++) {
    const left = digits[i];
    const right = digits[i + 1];
    const sameParity = (Number(left) - Number(right)) % 2 === 0;
    if (left > right && sameParity) {
      digits[i] = right;
      digits[i + 1] = left;
      break;
    }
  }
  return digits.join("");
}
