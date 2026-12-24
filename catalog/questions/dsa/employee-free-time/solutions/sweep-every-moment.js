/**
 * @param {number[][]} schedule
 * @return {number[][]}
 */
function freeTime(schedule) {
  const blocks = [];
  for (const flat of schedule) {
    for (let i = 0; i + 1 < flat.length; i += 2) blocks.push([flat[i], flat[i + 1]]);
  }
  if (!blocks.length) return [];
  let lo = Infinity, hi = -Infinity;
  for (const [start, end] of blocks) {
    lo = Math.min(lo, start);
    hi = Math.max(hi, end);
  }
  // busy[i] marks the unit of time from lo + i to lo + i + 1.
  const busy = new Uint8Array(hi - lo);
  for (const [start, end] of blocks) {
    for (let t = start - lo; t < end - lo; t++) busy[t] = 1;
  }
  const gaps = [];
  let i = 0;
  while (i < busy.length) {
    if (busy[i]) {
      i++;
      continue;
    }
    let j = i;
    while (j < busy.length && !busy[j]) j++;
    gaps.push([lo + i, lo + j]);
    i = j;
  }
  return gaps;
}
