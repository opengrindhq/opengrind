function maximumProduct(nums) {
  const values = [...nums].sort((a, b) => a - b); // by value: the default order compares text
  const n = values.length;
  const right = values[n - 1] * values[n - 2] * values[n - 3]; // the three largest
  const both = values[0] * values[1] * values[n - 1];          // the two smallest, possibly both negative, with the largest
  return Math.max(right, both);
}
