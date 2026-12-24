/**
 * @param {number[]} nums
 * @return {number}
 */
function findUnsortedSubarray(nums) {
  const n = nums.length;
  const ordered = [...nums].sort((a, b) => a - b);
  let left = 0;
  while (left < n && nums[left] === ordered[left]) left++;
  if (left === n) return 0;
  let right = n - 1;
  while (nums[right] === ordered[right]) right--;
  return right - left + 1;
}
