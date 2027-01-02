function findLonely(nums) {
  const counts = new Map();
  for (const x of nums) {
    const seen = (counts.get(x) || 0) + 1;
    counts.set(x, seen);
  }
  const lonely = [];
  for (const [value, copies] of counts) {
    const below = value - 1;
    const above = value + 1;
    if (copies === 1 && !counts.has(below) && !counts.has(above)) {
      lonely.push(value);
    }
  }
  return lonely;
}
