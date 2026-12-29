/**
 * @param {number[]} nums
 * @param {number[]} cost
 * @param {number} k
 * @return {number}
 */
function minimumCost(nums, cost, k) {
    const n = nums.length;
    // prefix[b]: the sum of the first b numbers. total[b]: the sum of the first b costs.
    const prefix = new Array(n + 1).fill(0);
    const total = new Array(n + 1).fill(0);
    for (let j = 0; j < n; j++) {
        prefix[j + 1] = prefix[j] + nums[j];
        total[j + 1] = total[j] + cost[j];
    }
    // best[b]: the cheapest way to cut the first b numbers into exactly `pieces` pieces, Infinity when there is none.
    let best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    let answer = Infinity;
    for (let pieces = 1; pieces <= n; pieces++) {
        const before = best;
        best = new Array(n + 1).fill(Infinity);
        for (let b = pieces; b <= n; b++) {
            // The last piece runs from cut a (after the first a numbers) to b, and all its costs share one rate.
            const rate = prefix[b] + k * pieces;
            let price = Infinity;
            for (let a = 0; a < b; a++) {
                const covered = total[b] - total[a];
                price = Math.min(price, before[a] + rate * covered);
            }
            best[b] = price;
        }
        answer = Math.min(answer, best[n]);
    }
    return answer;
}
