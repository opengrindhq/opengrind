/**
 * @param {number[][]} wall
 * @return {number}
 */
function leastBricks(wall) {
  let width = 0;
  for (const brick of wall[0]) width += brick;
  let fewest = wall.length;
  for (let line = 1; line < width; line++) {
    const cut = []; // the rows whose brick this line crosses
    for (let i = 0; i < wall.length; i++) {
      let position = 0;
      for (const brick of wall[i]) {
        position += brick;
        if (position >= line) break;
      }
      // The brick reached ends past the line, so the line runs through it.
      if (position > line) cut.push(i);
    }
    fewest = Math.min(fewest, cut.length);
  }
  return fewest;
}
