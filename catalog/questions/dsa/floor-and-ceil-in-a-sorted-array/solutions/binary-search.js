function floorAndCeil(nums, x) {
  const n = nums.length;
  let lo = 0, hi = n;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (nums[mid] < x) lo = mid + 1;
    else hi = mid;
  }
  const ceil = lo < n ? nums[lo] : -1;
  let floor;
  if (lo < n && nums[lo] === x) floor = x;
  else if (lo > 0) floor = nums[lo - 1];
  else floor = -1;
  return [floor, ceil];
}
