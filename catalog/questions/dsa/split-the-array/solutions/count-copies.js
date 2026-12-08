function isPossibleToSplit(nums) {
  const counts = new Map();
  for (const value of nums) {
    const seen = (counts.get(value) || 0) + 1;
    if (seen > 2) {
      return false;
    }
    counts.set(value, seen);
  }
  return true;
}
