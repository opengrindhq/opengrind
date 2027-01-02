function longestEqualPrefix(nums) {
  const count = new Map();
  const byCount = new Map();
  const get = (m, k) => m.get(k) || 0;
  let top = 0;
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    const size = i + 1;
    const c = get(count, nums[i]);
    if (c) byCount.set(c, get(byCount, c) - 1);
    count.set(nums[i], c + 1);
    byCount.set(c + 1, get(byCount, c + 1) + 1);
    top = Math.max(top, c + 1);
    const lone = get(byCount, 1);
    const atTop = get(byCount, top);
    const under = top - 1;
    const below = get(byCount, under);
    const withLone = 1 + atTop * top;      // one value once, the rest at the top count
    const withTop = top + below * under;   // one value at the top count, the rest one below
    // drop: the count of the value that gives up a copy, 0 when none can
    let drop = 0;
    if (top === 1 || (lone === 1 && withLone === size)) drop = 1;
    else if (atTop === 1 && withTop === size) drop = top;
    if (drop > 0) best = size;
  }
  return best;
}
