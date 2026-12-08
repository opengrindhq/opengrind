function isCovered(ranges, left, right) {
  const marks = new Array(52).fill(0);
  for (const [start, end] of ranges) {
    marks[start] += 1;
    marks[end + 1] -= 1;
  }
  let running = 0;
  for (let value = 1; value <= right; value++) {
    running += marks[value];
    if (value >= left && running <= 0) {
      return false;
    }
  }
  return true;
}
