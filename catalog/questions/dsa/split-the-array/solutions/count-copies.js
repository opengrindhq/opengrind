function isPossibleToSplit(nums) {
  const counts = new Map();
  for (const value of nums) {
    const copies = (counts.get(value) || 0) + 1;
    counts.set(value, copies);
    if (copies > 2) {
      return false;
    }
  }
  return true;
}
