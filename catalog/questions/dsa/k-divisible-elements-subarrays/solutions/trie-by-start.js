function countDistinct(nums, k, p) {
  const root = new Map();
  let count = 0;
  for (let start = 0; start < nums.length; start++) {
    let node = root;
    let divisible = 0;
    for (let end = start; end < nums.length; end++) {
      const x = nums[end];
      if (x % p === 0) {
        divisible++;
        if (divisible > k) break;
      }
      let child = node.get(x);
      if (child === undefined) {
        child = new Map();
        node.set(x, child);
        count++;
      }
      node = child;
    }
  }
  return count;
}
