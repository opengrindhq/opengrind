function maximumProduct(nums) {
  const top = [-Infinity, -Infinity, -Infinity]; // the three largest values, biggest first
  const low = [Infinity, Infinity];              // the two smallest values, smallest first
  for (const x of nums) {
    if (x > top[0]) { top[2] = top[1]; top[1] = top[0]; top[0] = x; }
    else if (x > top[1]) { top[2] = top[1]; top[1] = x; }
    else if (x > top[2]) { top[2] = x; }
    if (x < low[0]) { low[1] = low[0]; low[0] = x; }
    else if (x < low[1]) { low[1] = x; }
  }
  const right = top[0] * top[1] * top[2];
  const both = low[0] * low[1] * top[0];
  return Math.max(right, both);
}
