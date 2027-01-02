/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function minMoves(nums, limit) {
    const n = nums.length, pairs = n / 2;
    const sums = [], firsts = [], lasts = [];
    for (let i = 0; i < pairs; i++) {
        const low = Math.min(nums[i], nums[n - 1 - i]), high = Math.max(nums[i], nums[n - 1 - i]);
        // One move keeps one value and sets the other to anything from 1 to limit.
        sums.push(low + high);
        firsts.push(low + 1);       // keep the low value, set the other to 1
        lasts.push(high + limit);   // keep the high value, set the other to limit
    }
    let best = 2 * pairs;
    for (let total = 2; total <= 2 * limit; total++) {
        // A pair costs 0 when it makes the total now, 1 when one move can make it, and 2 otherwise.
        let cost = 0;
        for (let i = 0; i < pairs; i++) {
            if (sums[i] === total) continue;
            cost += firsts[i] <= total && total <= lasts[i] ? 1 : 2;
        }
        best = Math.min(best, cost);
    }
    return best;
}
