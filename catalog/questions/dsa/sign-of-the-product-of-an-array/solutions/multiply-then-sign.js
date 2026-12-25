function arraySign(nums) {
  let product = 1n;
  for (const x of nums) {
    product *= BigInt(x);
  }
  return Number(product > 0n) - Number(product < 0n);
}
