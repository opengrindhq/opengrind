function smallestDistancePair(nums, k) {
  let smallest = nums[0], largest = nums[0];
  for (const value of nums) {
    smallest = Math.min(smallest, value);
    largest = Math.max(largest, value);
  }
  let lo = 0, hi = largest - smallest;
  while (lo < hi) {
    const mid = Math.floor((lo + hi) / 2);
    let pairs = 0;
    for (let i = 0; i < nums.length; i++) {
      for (let j = i + 1; j < nums.length; j++) {
        if (Math.abs(nums[i] - nums[j]) <= mid) pairs++;
      }
    }
    if (pairs >= k) hi = mid;
    else lo = mid + 1;
  }
  return lo;
}
