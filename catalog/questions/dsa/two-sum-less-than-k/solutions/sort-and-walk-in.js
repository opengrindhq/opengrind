function twoSumLessThanK(nums, k) {
  const values = [...nums].sort((a, b) => a - b);
  let lo = 0;
  let hi = values.length - 1;
  let best = -1;
  while (lo < hi) {
    const small = values[lo];
    const large = values[hi];
    const total = small + large;
    if (total < k) {
      // large is the biggest partner left, so small can do no better.
      best = Math.max(best, total);
      lo++;
    } else {
      // small is the smallest partner left, so large is too big for every number left.
      hi--;
    }
  }
  return best;
}
