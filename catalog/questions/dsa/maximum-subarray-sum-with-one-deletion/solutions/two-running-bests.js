function maximumSum(arr) {
  let keep = arr[0]; // best sum of a part ending here, with nothing deleted
  let skip = -Infinity; // best sum of a part ending here, with one element deleted
  let best = arr[0];
  for (let i = 1; i < arr.length; i++) {
    const x = arr[i];
    // Deleting x leaves the best part that ended just before it.
    skip = Math.max(skip + x, keep);
    keep = Math.max(keep + x, x);
    best = Math.max(best, keep, skip);
  }
  return best;
}
