function siftDown(a, root, end) {
  while (true) {
    let child = 2 * root + 1;
    if (child >= end) return;
    if (child + 1 < end && a[child + 1] > a[child]) child++;
    if (a[root] >= a[child]) return;
    [a[root], a[child]] = [a[child], a[root]];
    root = child;
  }
}

function sortArray(nums) {
  const n = nums.length;
  for (let start = Math.floor(n / 2) - 1; start >= 0; start--) siftDown(nums, start, n);
  for (let end = n - 1; end > 0; end--) {
    [nums[0], nums[end]] = [nums[end], nums[0]];
    siftDown(nums, 0, end);
  }
  return nums;
}
