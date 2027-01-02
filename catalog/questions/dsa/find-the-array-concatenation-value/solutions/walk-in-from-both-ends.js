function findTheArrayConcVal(nums) {
  let left = 0, right = nums.length - 1;
  let total = 0;
  while (left < right) {
    const front = String(nums[left]), back = String(nums[right]);
    const joined = front + back;
    total += Number(joined);
    left++;
    right--;
  }
  if (left === right) total += nums[left]; // one number is left, with no partner
  return total;
}
