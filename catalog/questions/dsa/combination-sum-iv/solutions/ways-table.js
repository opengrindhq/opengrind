/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function combinationSum4(nums, target) {
    // ways[t] counts the sequences that add up to t.
    const ways = new Array(target + 1).fill(0);
    ways[0] = 1;
    for (let total = 1; total <= target; total++) {
        for (const x of nums) {
            if (x <= total) ways[total] += ways[total - x];
        }
    }
    return ways[target];
}
