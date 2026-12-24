/**
 * @param {number[][]} wall
 * @return {number}
 */
function leastBricks(wall) {
  const joins = new Map(); // position -> how many rows have a join there
  let best = 0;
  for (const row of wall) {
    let position = 0;
    // The last brick ends at the wall's side, which is not a join.
    for (let i = 0; i + 1 < row.length; i++) {
      const brick = row[i];
      position += brick;
      const count = (joins.get(position) || 0) + 1;
      joins.set(position, count);
      best = Math.max(best, count);
    }
  }
  const crossed = wall.length - best;
  return crossed;
}
