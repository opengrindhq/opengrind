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
      const partners = hi - lo; // every position after lo, up to hi
      const pairSum = values[lo] + values[hi];
      if (pairSum <= limit) {
        // Within the limit with the largest partner, so within it with every partner.
        total += partners;
        lo++;
      } else {
        hi--;
      }
    }
    return total;
  };

  const upToUpper = atMost(upper);
  const belowLower = atMost(lower - 1);
  return upToUpper - belowLower;
}
