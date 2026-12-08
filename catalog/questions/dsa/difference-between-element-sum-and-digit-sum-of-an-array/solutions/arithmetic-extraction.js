function differenceOfSum(nums) {
  let elemSum = 0;
  let digitSum = 0;
  for (const x of nums) {
    elemSum += x;
    let val = x;
    while (val > 0) {
      digitSum += val % 10;
      val = Math.floor(val / 10);
    }
  }
  return Math.abs(elemSum - digitSum);
}
