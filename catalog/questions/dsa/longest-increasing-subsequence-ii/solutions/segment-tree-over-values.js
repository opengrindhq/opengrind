function lengthOfLIS(nums, k) {
  const size = 1 << 17; // leaves cover the values 0 to 131071, enough for 1 to 100000
  const tree = new Int32Array(2 * size); // tree[node] is the best length stored in its range of values
  let best = 0;
  for (const v of nums) {
    // Best length ending at a value from v - k up to v - 1 (half-open range [lo, hi)).
    let lo = Math.max(v - k, 0) + size, hi = v + size;
    let found = 0;
    while (lo < hi) {
      if (lo & 1) found = Math.max(found, tree[lo++]);
      if (hi & 1) found = Math.max(found, tree[--hi]);
      lo >>= 1;
      hi >>= 1;
    }
    const length = found + 1;
    if (length > best) best = length;
    for (let pos = v + size; pos > 0 && tree[pos] < length; pos >>= 1) tree[pos] = length;
  }
  return best;
}
