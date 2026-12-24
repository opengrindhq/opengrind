function siftDown(arr, root, end) {
  while (true) {
    let child = 2 * root + 1;
    if (child >= end) return;
    if (child + 1 < end && arr[child + 1] > arr[child]) child++;
    if (arr[root] >= arr[child]) return;
    [arr[root], arr[child]] = [arr[child], arr[root]];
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
