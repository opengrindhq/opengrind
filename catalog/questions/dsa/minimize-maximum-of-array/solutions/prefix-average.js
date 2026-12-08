function minimizeArrayValue(nums) {
  let best = 0, total = 0;
  nums.forEach((value, i) => {
    total += value;
    best = Math.max(best, Math.floor((total + i) / (i + 1)));
  });
  return best;
}
