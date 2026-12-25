function maxProduct(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  const n = ordered.length;
  return (ordered[n - 1] - 1) * (ordered[n - 2] - 1);
}
