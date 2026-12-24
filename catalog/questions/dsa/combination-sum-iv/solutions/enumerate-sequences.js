/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function combinationSum4(nums, target) {
    // The number of sequences that add up to `remaining`.
    function count(remaining) {
        if (remaining === 0) {
            const whole = 1; // nothing left to add: one whole sequence
            return whole;
        }
        let ways = 0;
        for (const x of nums) {
            if (x <= remaining) ways += count(remaining - x); // x goes first, the rest makes what is left
        }
        return ways;
    }

    const total = count(target);
    return total;
}
