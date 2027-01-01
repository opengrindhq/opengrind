/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function maximumScore(a, b, c) {
    let total = 0;
    let biggest = 0;
    for (const pile of [a, b, c]) {
        total += pile;
        biggest = Math.max(biggest, pile);
    }
    const half = Math.floor(total / 2);  // every turn uses two stones
    const rest = total - biggest;  // every turn uses at least one stone from outside the biggest pile
    const score = Math.min(half, rest);
    return score;
}
