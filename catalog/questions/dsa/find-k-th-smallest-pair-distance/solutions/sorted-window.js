function smallestDistancePair(nums, k) {
  const a = [...nums].sort((x, y) => x - y);
  let lo = 0, hi = a[a.length - 1] - a[0];
  while (lo < hi) {
    const mid = Math.floor((lo + hi) / 2);
    let pairs = 0, left = 0;
    for (let right = 0; right < a.length; right++) {
      while (a[right] - a[left] > mid) left++;
      const partners = right - left;
      pairs += partners;
    }
    if (pairs >= k) hi = mid;
    else lo = mid + 1;
  }
  return lo;
}
