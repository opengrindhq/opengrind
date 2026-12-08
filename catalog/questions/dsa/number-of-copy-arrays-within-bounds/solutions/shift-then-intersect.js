function countCopies(original, bounds) {
  let low = bounds[0][0];
  let high = bounds[0][1];
  for (let i = 1; i < original.length; i++) {
    const shift = original[i] - original[0];
    low = Math.max(low, bounds[i][0] - shift);
    high = Math.min(high, bounds[i][1] - shift);
  }
  return Math.max(0, high - low + 1);
}
