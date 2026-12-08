function twoSumLessThanK(nums, k) {
  const values = [...nums].sort((a, b) => a - b);
  let lo = 0;
  let hi = values.length - 1;
  let best = -1;
  while (lo < hi) {
    const total = values[lo] + values[hi];
    if (total < k) {
      best = Math.max(best, total);
      lo++;
    } else {
      hi--;
    }
  }
  return best;
}
