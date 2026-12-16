function subsets(nums) {
  const result = [[]];
  for (const num of nums) {
    const copies = result.map((subset) => [...subset, num]);
    result.push(...copies);
  }
  return result;
}
