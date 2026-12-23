function nextGreaterElements(nums) {
  const n = nums.length;
  const result = new Array(n).fill(-1);
  const waiting = []; // positions still waiting for a larger value; the smallest value is on top
  for (let step = 0; step < 2 * n; step++) {
    const i = step % n; // the second walk reads the same positions again
    const value = nums[i];
    while (waiting.length > 0 && nums[waiting[waiting.length - 1]] < value) {
      const j = waiting.pop();
      result[j] = value;
    }
    if (step < n) {
      waiting.push(i);
    }
  }
  return result;
}
