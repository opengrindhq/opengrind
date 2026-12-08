function findTheArrayConcVal(nums) {
  let total = 0;
  let left = 0;
  let right = nums.length - 1;
  while (left < right) {
    total += Number(String(nums[left]) + String(nums[right]));
    left++;
    right--;
  }
  if (left === right) total += nums[left];
  return total;
}
