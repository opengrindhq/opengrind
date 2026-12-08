/**
 * @param {number[]} stones
 * @return {string[]}
 */
function gameOfStones(stones) {
    return stones.map((n) => (n === 3 ? 'Second' : 'First'));
}
