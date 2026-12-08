/**
 * @param {number[]} nums
 * @return {number}
 */
function findUnsortedSubarray(nums) {
  const n = nums.length;
  let right = -1;
  let biggest = nums[0];
  for (let i = 0; i < n; i++) {
    if (nums[i] < biggest) right = i;
    biggest = Math.max(biggest, nums[i]);
  }
  if (right === -1) return 0;

  let left = -1;
  let smallest = nums[n - 1];
  for (let i = n - 1; i >= 0; i--) {
    if (nums[i] > smallest) left = i;
    smallest = Math.min(smallest, nums[i]);
  }
  return right - left + 1;
}
