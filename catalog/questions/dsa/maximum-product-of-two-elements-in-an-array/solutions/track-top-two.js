function maxProduct(nums) {
  let best = 0;
  let second = 0;
  for (const x of nums) {
    if (x > best) {
      second = best;
      best = x;
    } else if (x > second) {
      second = x;
    }
  }
  const product = (best - 1) * (second - 1);
  return product;
}
