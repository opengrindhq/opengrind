function countDistinct(nums, k, p) {
  const seen = new Set();
  for (let start = 0; start < nums.length; start++) {
    for (let end = start; end < nums.length; end++) {
      const part = nums.slice(start, end + 1);
      let divisible = 0;
      for (const x of part) {
        if (x % p === 0) divisible++;
      }
      // Two equal arrays are different objects, so the set keeps their text.
      if (divisible <= k) seen.add(part.join(","));
    }
  }
  return seen.size;
}
