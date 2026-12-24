function countSmaller(nums) {
  const n = nums.length;
  const counts = [];
  for (let i = 0; i < n; i++) {
    let smaller = 0;
    for (let j = i + 1; j < n; j++) {
      const later = nums[j];
      if (later < nums[i]) {
        smaller++;
      }
    }
    counts.push(smaller);
  }
  return counts;
}
