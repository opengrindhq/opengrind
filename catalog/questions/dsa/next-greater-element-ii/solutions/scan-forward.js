function nextGreaterElements(nums) {
  const n = nums.length;
  const result = [];
  for (let i = 0; i < n; i++) {
    let answer = -1;
    for (let step = 1; step < n; step++) {
      const value = nums[(i + step) % n];
      if (value > nums[i]) {
        answer = value;
        break;
      }
    }
    result.push(answer);
  }
  return result;
}
