/**
 * @param {number[]} nums
 * @param {number} lower
 * @param {number} upper
 * @return {number}
 */
function countFairPairs(nums, lower, upper) {
  let total = 0;
  const n = nums.length;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      const pairSum = nums[i] + nums[j];
      if (lower <= pairSum && pairSum <= upper) {
        total++;
      }
    }
  }
  return total;
}
