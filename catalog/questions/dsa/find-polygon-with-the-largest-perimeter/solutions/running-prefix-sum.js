function largestPerimeter(nums) {
  nums.sort((a, b) => a - b);
  let runningSum = 0;
  let best = -1;
  for (const x of nums) {
    if (runningSum > x) {
      best = runningSum + x;
    }
    runningSum += x;
  }
  return best;
}
