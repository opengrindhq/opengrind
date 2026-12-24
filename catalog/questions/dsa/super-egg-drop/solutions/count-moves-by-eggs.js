/**
 * @param {number} k
 * @param {number} n
 * @return {number}
 */
function superEggDrop(k, n) {
    // covered[j]: floors that j eggs can settle with the drops so far
    const covered = new Array(k + 1).fill(0);
    let moves = 0;
    while (covered[k] < n) {
        moves++;
        for (let j = k; j > 0; j--) {
            const below = covered[j - 1]; // the egg breaks: one egg and one drop fewer
            const above = covered[j];     // the egg survives: one drop fewer
            covered[j] = below + 1 + above;
        }
    }
    return moves;
}
