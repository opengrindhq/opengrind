function maxValueAfterReverse(nums) {
  const n = nums.length;
  let best = 0;
  for (let left = 0; left < n; left++) {
    for (let right = left; right < n; right++) {
      const piece = nums.slice(left, right + 1).reverse();
      const turned = [...nums.slice(0, left), ...piece, ...nums.slice(right + 1)];
      let score = 0;
      for (let i = 0; i + 1 < n; i++) score += Math.abs(turned[i] - turned[i + 1]);
      best = Math.max(best, score);
    }
  }
  return best;
}
