function isCovered(ranges, left, right) {
  const marks = new Array(52).fill(0);
  for (const [start, end] of ranges) {
    marks[start] += 1;
    const after = end + 1;
    marks[after] -= 1;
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
