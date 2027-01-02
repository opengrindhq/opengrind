function longestEqualPrefix(nums) {
  const count = new Map();
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    const size = i + 1;
    count.set(nums[i], (count.get(nums[i]) || 0) + 1);
    for (const v of count.keys()) {
      const left = new Set(); // the different counts left after one copy of v goes
      for (let [value, c] of count) {
        if (value === v) c--;
        if (c > 0) left.add(c);
      }
      if (left.size <= 1) {
        best = size;
        break;
      }
    }
  }
  return best;
}
