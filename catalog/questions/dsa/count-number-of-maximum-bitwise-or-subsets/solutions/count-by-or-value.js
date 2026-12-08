/**
 * @param {number[]} nums
 * @return {number}
 */
function countMaxOrSubsets(nums) {
    let ways = new Map();
    for (const x of nums) {
        const grown = new Map(ways);
        for (const [value, count] of ways) {
            const merged = value | x;
            grown.set(merged, (grown.get(merged) || 0) + count);
        }
        grown.set(x, (grown.get(x) || 0) + 1);
        ways = grown;
    }
    let best = 0;
    for (const value of ways.keys()) {
        best = Math.max(best, value);
    }
    return ways.get(best);
}
