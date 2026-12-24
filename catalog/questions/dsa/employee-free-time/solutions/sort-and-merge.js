/**
 * @param {number[][]} schedule
 * @return {number[][]}
 */
function freeTime(schedule) {
  const blocks = [];
  for (const flat of schedule) {
    for (let i = 0; i + 1 < flat.length; i += 2) blocks.push([flat[i], flat[i + 1]]);
  }
  blocks.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
  const merged = [];
  for (const [start, end] of blocks) {
    if (merged.length && start <= merged[merged.length - 1][1]) {
      // Overlapping or touching: the kept block ends at the later of the two ends.
      const last = merged[merged.length - 1];
      last[1] = Math.max(last[1], end);
    } else {
      merged.push([start, end]);
    }
  }
  // Each gap runs from the end of one kept block to the start of the next.
  const gaps = [];
  for (let i = 0; i + 1 < merged.length; i++) gaps.push([merged[i][1], merged[i + 1][0]]);
  return gaps;
}
