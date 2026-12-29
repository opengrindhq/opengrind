function mergeNeighbours(nums) {
  const items = nums.slice();
  let i = 0;
  while (i < items.length - 1) {
    const left = items[i];
    const right = items[i + 1];
    const shared = gcd(left, right);
    if (shared > 1) {
      const merged = (left / shared) * right;
      items.splice(i, 2, merged);
      i = Math.max(0, i - 1);
    } else {
      i++;
    }
  }
  return items;
}

function gcd(a, b) {
  while (b !== 0) {
    [a, b] = [b, a % b];
  }
  return a;
}
