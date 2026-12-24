function find132pattern(nums) {
  let middle = -Infinity; // the largest value popped so far; a bigger one stands on its left
  const stack = []; // values with no bigger one on their left yet, smallest on top
  for (let i = nums.length - 1; i >= 0; i--) {
    const value = nums[i];
    if (value < middle) {
      return true;
    }
    while (stack.length > 0 && stack[stack.length - 1] < value) {
      middle = stack.pop();
    }
    stack.push(value);
  }
  return false;
}
