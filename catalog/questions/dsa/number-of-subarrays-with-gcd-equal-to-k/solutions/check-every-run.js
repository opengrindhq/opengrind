function countSubarraysWithGcd(nums, k) {
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  let total = 0;
  for (let i = 0; i < nums.length; i++) {
    let g = 0;
    for (let j = i; j < nums.length; j++) {
      g = gcd(g, nums[j]);
      if (g === k) {
        total++;
      }
    }
  }
  return total;
}
