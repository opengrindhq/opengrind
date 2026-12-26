function isCovered(ranges, left, right) {
  for (let value = left; value <= right; value++) {
    const covered = ranges.some(([start, end]) => start <= value && value <= end);
    if (!covered) {
      return false;
    }
  }
  return true;
}
