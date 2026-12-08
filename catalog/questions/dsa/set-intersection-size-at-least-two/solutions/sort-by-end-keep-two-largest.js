function intersectionSizeTwo(intervals) {
  const sorted = intervals.slice().sort((x, y) => (x[1] - y[1]) || (y[0] - x[0]));
  // a < b are the two largest numbers chosen so far; -2 is below every start.
  let a = -2, b = -2, size = 0;
  for (const [start, end] of sorted) {
    if (start > b) {
      a = end - 1;
      b = end;
      size += 2;
    } else if (start > a) {
      a = b;
      b = end;
      size += 1;
    }
  }
  return size;
}
