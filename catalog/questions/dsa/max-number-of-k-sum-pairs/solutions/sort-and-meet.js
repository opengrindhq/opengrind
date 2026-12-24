function maxOperations(nums, k) {
  const ordered = [...nums].sort((a, b) => a - b);
  let low = 0;
  let high = ordered.length - 1;
  let operations = 0;
  while (low < high) {
    const small = ordered[low];
    const large = ordered[high];
    const total = small + large;
    if (total === k) {
      operations++;
      low++;
      high--;
    } else if (total < k) {
      low++; // small is short of k even with the largest number left
    } else {
      high--; // large is over k even with the smallest number left
    }
  }
  return operations;
}
