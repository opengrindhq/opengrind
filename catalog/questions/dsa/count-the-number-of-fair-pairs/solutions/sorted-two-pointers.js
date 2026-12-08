/**
 * @param {number[]} nums
 * @param {number} lower
 * @param {number} upper
 * @return {number}
 */
function countFairPairs(nums, lower, upper) {
  const values = [...nums].sort((a, b) => a - b);

  // Pairs whose sum is at most limit. The two ends walk inward.
  const atMost = (limit) => {
    let total = 0;
    let lo = 0, hi = values.length - 1;
    while (lo < hi) {
      if (values[lo] + values[hi] <= limit) {
        total += hi - lo;
        lo++;
      } else {
        hi--;
      }
    }
    return total;
  };

  return atMost(upper) - atMost(lower - 1);
}
