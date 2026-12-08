function arrayPairSum(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  let total = 0;
  for (let i = 0; i < ordered.length; i += 2) {
    total += ordered[i];
  }
  return total;
}
