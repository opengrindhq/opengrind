function differenceOfSum(nums) {
  let elemSum = 0;
  let digitSum = 0;
  for (const x of nums) {
    elemSum += x;
    let val = x;
    while (val > 0) {
      const digit = val % 10;
      digitSum += digit;
      val = Math.floor(val / 10);
    }
  }
  return Math.abs(elemSum - digitSum);
}
