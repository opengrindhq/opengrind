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
  for (let j = n - 1; j >= 0; j--) {
    if (nums[j] > smallest) left = j;
    smallest = Math.min(smallest, nums[j]);
  }
  return right - left + 1;
}
