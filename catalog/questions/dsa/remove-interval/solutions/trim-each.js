/**
 * @param {number[][]} intervals
 * @param {number[]} toBeRemoved
 * @return {number[][]}
 */
function removeInterval(intervals, toBeRemoved) {
  const [ra, rb] = toBeRemoved;
  const result = [];
  for (const [a, b] of intervals) {
    if (a < ra) result.push([a, Math.min(b, ra)]);
    if (rb < b) result.push([Math.max(a, rb), b]);
  }
  return result;
}
