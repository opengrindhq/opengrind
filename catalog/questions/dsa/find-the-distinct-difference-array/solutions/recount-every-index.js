function distinctDifferenceArray(nums) {
  const n = nums.length;
  const diff = [];
  for (let i = 0; i < n; i++) {
    // The left part is nums[0..i]; the right part is everything after index i.
    const prefix = new Set(nums.slice(0, i + 1));
    const tail = new Set(nums.slice(i + 1));
    const left = prefix.size;
    const right = tail.size;
    const entry = left - right;
    diff.push(entry);
  }
  return diff;
}
