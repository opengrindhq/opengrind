/**
 * @param {number} n
 * @return {number}
 */
function twoEggDrop(n) {
    let moves = 0;
    let covered = 0;  // floors the planned drops can settle so far
    while (covered < n) {
        moves++;
        // The next drop in the plan covers one floor more than the drop after it.
        covered += moves;
    }
    return moves;
}
