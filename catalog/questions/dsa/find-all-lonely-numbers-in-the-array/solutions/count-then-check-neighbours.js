function findLonely(nums) {
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  const lonely = [];
  for (const [value, times] of counts) {
    const below = value - 1;
    const above = value + 1;
    if (times === 1 && !counts.has(below) && !counts.has(above)) {
      lonely.push(value);
    }
  }
  return lonely;
}
