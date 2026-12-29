function partitionArray(nums, k) {
  const ordered = [...nums].sort((a, b) => a - b);
  let groups = 0;
  let start = 0; // the first number of the open group, which is its smallest
  let open = false;
  for (const x of ordered) {
    const gap = x - start;
    if (!open || gap > k) {
      groups++;
      start = x;
      open = true;
    }
  }
  return groups;
}
