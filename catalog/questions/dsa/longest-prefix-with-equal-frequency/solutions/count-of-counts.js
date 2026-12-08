function longestEqualPrefix(nums) {
  const count = new Map();
  const byCount = new Map();
  const get = (m, k) => m.get(k) || 0;
  let top = 0;
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    const c = get(count, nums[i]);
    if (c) byCount.set(c, get(byCount, c) - 1);
    count.set(nums[i], c + 1);
    byCount.set(c + 1, get(byCount, c + 1) + 1);
    top = Math.max(top, c + 1);
    const n = i + 1;
    const good = top === 1
      || (get(byCount, 1) === 1 && get(byCount, top) * top === n - 1)
      || (get(byCount, top) === 1 && get(byCount, top - 1) * (top - 1) + top === n);
    if (good) best = n;
  }
  return best;
}
