function lengthOfLIS(nums, k) {
  const best = []; // best[i] is the longest valid subsequence that ends at nums[i]
  let longest = 0;
  for (let i = 0; i < nums.length; i++) {
    const v = nums[i];
    const low = Math.max(v - k, 0); // v can follow any value from low up to v - 1
    let found = 0;
    for (let j = 0; j < i; j++) {
      if (low <= nums[j] && nums[j] < v) found = Math.max(found, best[j]);
    }
    const length = found + 1;
    best.push(length);
    longest = Math.max(longest, length);
  }
  return longest;
}
