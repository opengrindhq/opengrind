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
  for (const [s, e] of blocks) {
    if (merged.length && s <= merged[merged.length - 1][1]) {
      const last = merged[merged.length - 1];
      last[1] = Math.max(last[1], e);
    } else {
      merged.push([s, e]);
    }
  }
  const gaps = [];
  for (let i = 0; i + 1 < merged.length; i++) gaps.push([merged[i][1], merged[i + 1][0]]);
  return gaps;
}
