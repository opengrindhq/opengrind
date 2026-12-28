function sumOfBeauties(nums) {
  const n = nums.length;
  let total = 0;
  for (let i = 1; i < n - 1; i++) {
    const x = nums[i];
    let aboveBefore = true;
    for (let j = 0; j < i && aboveBefore; j++) {
      aboveBefore = nums[j] < x;
    }
    let belowAfter = aboveBefore;
    for (let j = i + 1; j < n && belowAfter; j++) {
      belowAfter = x < nums[j];
    }
    let score = 0;
    if (aboveBefore && belowAfter) {
      score = 2;
    } else if (nums[i - 1] < x && x < nums[i + 1]) {
      score = 1;
    }
    total += score;
  }
  return total;
}
