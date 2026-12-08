function subtractProductAndSum(n) {
  let product = 1;
  let total = 0;
  while (n > 0) {
    const digit = n % 10;
    product *= digit;
    total += digit;
    n = Math.floor(n / 10);
  }
  return product - total;
}
