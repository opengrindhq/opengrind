function nextGreaterElements(nums) {
  const n = nums.length;
  const result = new Array(n).fill(-1);
  const waiting = []; // positions still waiting for a larger value
  for (let step = 0; step < 2 * n; step++) {
    const i = step % n;
    while (waiting.length > 0 && nums[waiting[waiting.length - 1]] < nums[i]) {
      result[waiting.pop()] = nums[i];
    }
    if (step < n) {
      waiting.push(i);
    }
  }
  return result;
}
