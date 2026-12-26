function arithmeticTriplets(nums, diff) {
  const seen = new Set(nums);
  let count = 0;
  for (const x of nums) {
    const middle = x + diff;
    const third = x + 2 * diff;
    if (seen.has(middle) && seen.has(third)) {
      count++;
    }
  }
  return count;
}
