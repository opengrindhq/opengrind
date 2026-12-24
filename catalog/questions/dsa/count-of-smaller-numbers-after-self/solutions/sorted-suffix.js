function countSmaller(nums) {
  const ordered = []; // values to the right of the current position, kept sorted
  const counts = new Array(nums.length).fill(0);
  for (let i = nums.length - 1; i >= 0; i--) {
    const place = firstNotSmaller(ordered, nums[i]);
    counts[i] = place;
    ordered.splice(place, 0, nums[i]);
  }
  return counts;
}

// Binary search for the first place whose value is not smaller than the target.
function firstNotSmaller(ordered, target) {
  let low = 0;
  let high = ordered.length;
  while (low < high) {
    const mid = Math.floor((low + high) / 2);
    if (ordered[mid] < target) {
      low = mid + 1;
    } else {
      high = mid;
    }
  }
  return low;
}
