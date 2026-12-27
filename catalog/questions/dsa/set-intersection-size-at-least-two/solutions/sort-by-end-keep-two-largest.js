function intersectionSizeTwo(intervals) {
  // Earliest end first. Intervals with the same end take the larger start first.
  const ordered = intervals.slice().sort((x, y) => (x[1] - y[1]) || (y[0] - x[0]));
  // prev < last are the two largest numbers picked so far; -2 is below every start.
  let prev = -2, last = -2, size = 0;
  for (const [start, end] of ordered) {
    if (start > last) {
      // Neither pick lies inside, so take the last two numbers of this interval.
      prev = end - 1;
      last = end;
      size += 2;
    } else if (start > prev) {
      // Only the larger pick lies inside, so one more number, the end, is enough.
      prev = last;
      last = end;
      size += 1;
    }
  }
  return size;
}
