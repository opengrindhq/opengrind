function countOccurrences(arr, target) {
  // The first position whose value is at least x, or arr.length if there is none.
  const firstAtLeast = (x) => {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      const value = arr[mid];
      if (value < x) lo = mid + 1;
      else hi = mid;
    }
    return lo;
  };
  const start = firstAtLeast(target);    // how many values are below target
  const end = firstAtLeast(target + 1);  // how many values are target or less
  return end - start;
}
