function validPartition(nums) {
  const n = nums.length;
  // Start positions still to try. Every choice is explored; nothing is remembered.
  const todo = [0];
  while (todo.length > 0) {
    const start = todo.pop();
    if (start === n) return true;
    if (start + 2 <= n && nums[start] === nums[start + 1]) todo.push(start + 2);
    if (start + 3 <= n) {
      const a = nums[start], b = nums[start + 1], c = nums[start + 2];
      if ((a === b && b === c) || (b === a + 1 && c === b + 1)) todo.push(start + 3);
    }
  }
  return false;
}
