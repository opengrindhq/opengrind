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
    const even = position.length - odd;
    return Math.min(odd, even); // the smaller group changes sides, one paid step per chip
}
