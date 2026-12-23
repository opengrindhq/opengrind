function minGroups(intervals) {
  const n = intervals.length;
  const starts = new Int32Array(n);
  const ends = new Int32Array(n);
  for (let i = 0; i < n; i++) {
    starts[i] = intervals[i][0];
    ends[i] = intervals[i][1];
  }
  starts.sort();
  ends.sort();

  let s = 0;
  let e = 0;
  let cur = 0;
  let ans = 0;

  while (s < n) {
    const start = starts[s];
    const end = ends[e];
    if (start <= end) { // at a tie the start goes first
      cur++;
      if (cur > ans) {
        ans = cur;
      }
      s++;
    } else {
      cur--;
      e++;
    }
  }

  return ans;
}
