function countCopies(original, bounds) {
  let low = bounds[0][0];
  let high = bounds[0][1];
  for (let i = 1; i < original.length; i++) {
    const shift = original[i] - original[0];
    const firstLow = bounds[i][0] - shift;
    const firstHigh = bounds[i][1] - shift;
    low = Math.max(low, firstLow);
    high = Math.min(high, firstHigh);
  }
  return Math.max(0, high - low + 1);
}
