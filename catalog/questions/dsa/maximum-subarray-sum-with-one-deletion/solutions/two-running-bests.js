function maximumSum(arr) {
  let keep = arr[0]; // best sum of a part ending here, with nothing deleted
  let skip = -Infinity; // best sum of a part ending here, with one element deleted
  let best = arr[0];
  for (let i = 1; i < arr.length; i++) {
    const x = arr[i];
    const longerSkip = skip + x; // the deletion came earlier, so x joins that part
    const longerKeep = keep + x; // nothing is deleted, and x joins that part
    // Deleting x leaves the best part that ended just before it.
    skip = Math.max(longerSkip, keep);
    keep = Math.max(longerKeep, x);
    best = Math.max(best, keep, skip);
  }
  return best;
}
