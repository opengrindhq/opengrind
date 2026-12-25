function buildArray(nums) {
  const n = nums.length;
  // Each slot becomes its old value plus n times its answer.
  for (let i = 0; i < n; i++) {
    const named = nums[i];
    // The remainder by n is the old value, even in a slot that has already changed.
    const answer = nums[named] % n;
    const both = nums[i] + n * answer;
    nums[i] = both;
  }
  // Dividing by n drops the old value and leaves the answer.
  for (let i = 0; i < n; i++) {
    nums[i] = Math.floor(nums[i] / n);
  }
  return nums;
}
