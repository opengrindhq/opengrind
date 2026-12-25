function arrayPairSum(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  let total = 0;
  for (let i = 0; i < ordered.length; i += 2) {
    const smaller = ordered[i];
    total += smaller;
  }
  return total;
}
