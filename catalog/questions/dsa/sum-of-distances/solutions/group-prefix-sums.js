function distance(nums) {
  const positions = new Map();  // value -> its positions, in increasing order
  nums.forEach((value, j) => {
    if (!positions.has(value)) positions.set(value, []);
    positions.get(value).push(j);
  });
  const arr = new Array(nums.length).fill(0);
  for (const group of positions.values()) {
    const m = group.length;
    const total = group.reduce((a, b) => a + b, 0);
    let before = 0;  // the sum of the positions already passed in this group
    group.forEach((i, p) => {
      const ahead = m - 1 - p;  // p positions are passed, this many are still ahead
      const after = total - before - i;  // the sum of the positions still ahead
      const leftBlock = p * i;
      const rightBlock = ahead * i;
      const left = leftBlock - before;
      const right = after - rightBlock;
      arr[i] = left + right;
      before += i;
    });
  }
  return arr;
}
