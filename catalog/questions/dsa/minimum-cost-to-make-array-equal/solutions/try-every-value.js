/**
 * @param {number[]} nums
 * @param {number[]} cost
 * @return {number}
 */
function minCost(nums, cost) {
    let best = null;
    for (const target of new Set(nums)) {
        // What each position pays: its price for every step it is away from the target.
        const pieces = nums.map((value, i) => cost[i] * Math.abs(value - target));
        let total = 0;
        for (const piece of pieces) {
            total += piece;
        }
        if (best === null || total < best) {
            best = total;
        }
    }
    return best;
}
