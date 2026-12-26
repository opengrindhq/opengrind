function replaceElements(arr) {
  const result = new Array(arr.length);
  let best = -1;
  for (let i = arr.length - 1; i >= 0; i--) {
    result[i] = best;
    const value = arr[i];
    best = Math.max(best, value);
  }
  return result;
}
