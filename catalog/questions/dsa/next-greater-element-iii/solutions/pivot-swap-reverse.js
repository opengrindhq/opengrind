function nextGreaterElement(n) {
  const digits = String(n).split('');
  let i = digits.length - 2;
  while (i >= 0 && digits[i] >= digits[i + 1]) i--;
  if (i < 0) return -1;
  let j = digits.length - 1;
  while (digits[j] <= digits[i]) j--;
  [digits[i], digits[j]] = [digits[j], digits[i]];
  for (let a = i + 1, b = digits.length - 1; a < b; a++, b--) {
    [digits[a], digits[b]] = [digits[b], digits[a]];
  }
  const result = Number(digits.join(''));
  return result > 2147483647 ? -1 : result;
}
