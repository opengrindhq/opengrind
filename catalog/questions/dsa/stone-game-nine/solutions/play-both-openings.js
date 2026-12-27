/**
 * @param {number[]} stones
 * @return {boolean}
 */
function aliceWins(stones) {
  for (const first of [2, 1]) { // Alice opens with a stone this far over a multiple of 3
    const piles = [[], [], []];
    for (const value of stones) piles[value % 3].push(value);
    let player = "Alice", other = "Bob";
    let total = 0, left = stones.length, kind = first;
    while (piles[kind].length > 0) {
      const stone = piles[kind].pop();
      total += stone;
      left--;
      [player, other] = [other, player];
      const over = total % 3;
      kind = piles[over].length > 0 ? over : 0; // the one safe group, or a spare
    }
    // `player` has no safe stone. That loses only if a stone is left to take.
    if (left > 0 && player === "Bob") return true;
  }
  return false;
}
