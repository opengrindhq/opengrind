function diagonalPrime(nums) {
  const isPrime = (v) => {
    if (v < 2) return false;
    for (let d = 2; d < v; d++) {
      if (v % d === 0) return false;
    }
    return true;
  };

  const n = nums.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    for (const col of [i, n - 1 - i]) {
      const v = nums[i][col];
      if (v > best && isPrime(v)) best = v;
    }
  }
  return best;
}
