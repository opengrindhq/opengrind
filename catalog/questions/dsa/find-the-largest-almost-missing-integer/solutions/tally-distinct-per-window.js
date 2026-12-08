function largestInteger(nums, k) {
  const tally = new Map();
  for (let start = 0; start + k <= nums.length; start++) {
    for (const x of new Set(nums.slice(start, start + k))) {
      tally.set(x, (tally.get(x) || 0) + 1);
    }
  }
  let best = -1;
  for (const [x, count] of tally) {
    if (count === 1 && x > best) best = x;
  }
  return best;
}
