function findLonely(nums) {
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  const lonely = [];
  for (const [x, times] of counts) {
    if (times === 1 && !counts.has(x - 1) && !counts.has(x + 1)) {
      lonely.push(x);
    }
  }
  return lonely;
}
