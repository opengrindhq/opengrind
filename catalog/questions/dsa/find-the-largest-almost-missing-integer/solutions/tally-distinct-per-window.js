function largestInteger(nums, k) {
  const tally = new Map();
  for (let start = 0; start + k <= nums.length; start++) {
    const distinct = new Set(nums.slice(start, start + k));
    for (const x of distinct) {
      tally.set(x, (tally.get(x) || 0) + 1);
    }
  }
  let best = -1;
  for (const [x, count] of tally) {
    if (count === 1 && x > best) best = x;
  }
  return best;
}
