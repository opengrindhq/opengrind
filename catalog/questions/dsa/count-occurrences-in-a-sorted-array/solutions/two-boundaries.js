function countOccurrences(arr, target) {
  const firstAtLeast = (v) => {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (arr[mid] < v) lo = mid + 1;
      else hi = mid;
    }
    return lo;
  };
  return firstAtLeast(target + 1) - firstAtLeast(target);
}
