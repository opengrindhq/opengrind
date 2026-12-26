function largestPerimeter(nums) {
  nums.sort((a, b) => a - b);
  let best = -1;
  for (let i = 2; i < nums.length; i++) {
    let shorterSum = 0;
    for (let j = 0; j < i; j++) {
      shorterSum += nums[j];
    }
    if (shorterSum > nums[i]) {
      best = shorterSum + nums[i];
    }
  }
  return best;
}
