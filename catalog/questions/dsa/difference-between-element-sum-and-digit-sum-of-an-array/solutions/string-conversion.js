function differenceOfSum(nums) {
  let elemSum = 0;
  for (const x of nums) elemSum += x;
  let digitSum = 0;
  for (const x of nums) {
    const digits = String(x);
    for (const ch of digits) {
      digitSum += Number(ch);
    }
  }
  return Math.abs(elemSum - digitSum);
}
