function diagonalPrime(nums) {
  const isPrime = (v) => {
    if (v < 2) return false;
    for (let d = 2; d * d <= v; d++) {
      if (v % d === 0) return false;
    }
    return true;
  };

  const n = nums.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    const mirror = n - 1 - i;
    const a = nums[i][i];
    const b = nums[i][mirror];
    if (a > best && isPrime(a)) best = a;
    if (b > best && isPrime(b)) best = b;
  }
  return best;
}
