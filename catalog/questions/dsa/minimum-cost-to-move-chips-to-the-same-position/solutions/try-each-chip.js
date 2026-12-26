/**
 * @param {number[]} position
 * @return {number}
 */
function minCostToMoveChips(position) {
    let best = position.length;
    for (const target of position) {
        let cost = 0;
        for (const p of position) {
            const distance = Math.abs(p - target);
            const pay = distance % 2; // moves of 2 are free, so only a leftover step is paid
            cost += pay;
        }
        best = Math.min(best, cost);
    }
    return best;
}
