function largestPerimeter(nums) {
  nums.sort((a, b) => a - b);
  let runningSum = 0;
  let ans = -1;
  for (const x of nums) {
    if (runningSum > x) {
      ans = runningSum + x;
    }
    runningSum += x;
  }
  return ans;
}
