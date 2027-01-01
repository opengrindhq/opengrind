function countSubarrays(nums) {
  let count = 0;
  for (let i = 0; i + 2 < nums.length; i++) {
    const first = nums[i], middle = nums[i + 1], third = nums[i + 2];
    const ends = first + third;
    const half = middle / 2;  // the exact half: 3 gives 1.5, which no sum of integers equals
    if (ends === half) count++;
  }
  return count;
}
