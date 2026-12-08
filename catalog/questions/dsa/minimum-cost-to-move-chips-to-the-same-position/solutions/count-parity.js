/**
 * @param {number[]} position
 * @return {number}
 */
function minCostToMoveChips(position) {
    let odd = 0;
    for (const p of position) {
        if (p % 2 !== 0) {
            odd++;
        }
    }
    return Math.min(odd, position.length - odd);
}
