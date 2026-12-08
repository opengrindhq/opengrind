function addNegabinary(arr1, arr2) {
  let i = arr1.length - 1, j = arr2.length - 1, carry = 0;
  const digits = [];
  while (i >= 0 || j >= 0 || carry !== 0) {
    let total = carry;
    if (i >= 0) total += arr1[i--];
    if (j >= 0) total += arr2[j--];
    const digit = ((total % 2) + 2) % 2;
    digits.push(digit);
    carry = -((total - digit) / 2);
  }
  while (digits.length > 1 && digits[digits.length - 1] === 0) digits.pop();
  return digits.reverse();
}
