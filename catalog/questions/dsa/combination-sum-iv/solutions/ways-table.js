/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function combinationSum4(nums, target) {
    // ways[t] counts the sequences that add up to t. The empty sequence is the one way to make 0.
    const ways = new Array(target + 1).fill(0);
    ways[0] = 1;
    for (let total = 1; total <= target; total++) {
        let count = 0;
        for (const x of nums) {
            if (x <= total) count += ways[total - x]; // x goes first, the rest makes total - x
        }
        ways[total] = count;
    }
    return ways[target];
}
