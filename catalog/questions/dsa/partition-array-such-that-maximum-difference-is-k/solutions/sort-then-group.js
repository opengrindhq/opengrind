function partitionArray(nums, k) {
  const sorted = [...nums].sort((a, b) => a - b);
  let groups = 0;
  let start = 0;
  let open = false;
  for (const x of sorted) {
    if (!open || x - start > k) {
      groups++;
      start = x;
      open = true;
    }
  }
  return groups;
}
