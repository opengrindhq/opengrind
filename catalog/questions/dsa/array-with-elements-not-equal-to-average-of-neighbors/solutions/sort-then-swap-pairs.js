function rearrangeArray(nums) {
  const result = [...nums].sort((x, y) => x - y);
  for (let i = 1; i + 1 < result.length; i += 2) {
    [result[i], result[i + 1]] = [result[i + 1], result[i]];
  }
  return result;
}
