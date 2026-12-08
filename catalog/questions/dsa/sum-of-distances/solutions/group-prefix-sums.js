function distance(nums) {
  const positions = new Map();
  nums.forEach((value, i) => {
    if (!positions.has(value)) positions.set(value, []);
    positions.get(value).push(i);
  });
  const arr = new Array(nums.length).fill(0);
  for (const group of positions.values()) {
    const m = group.length;
    const total = group.reduce((a, b) => a + b, 0);
    let before = 0;  // the sum of the positions already passed in this group
    group.forEach((i, p) => {
      const left = i * p - before;
      const right = (total - before - i) - i * (m - 1 - p);
      arr[i] = left + right;
      before += i;
    });
  }
  return arr;
}
