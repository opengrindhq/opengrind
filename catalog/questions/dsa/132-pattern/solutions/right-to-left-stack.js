function find132pattern(nums) {
  let bestTwo = -Infinity; // largest middle candidate popped so far
  const waiting = [];
  for (let i = nums.length - 1; i >= 0; i--) {
    if (nums[i] < bestTwo) {
      return true;
    }
    while (waiting.length > 0 && waiting[waiting.length - 1] < nums[i]) {
      bestTwo = waiting.pop();
    }
    waiting.push(nums[i]);
  }
  return false;
}
