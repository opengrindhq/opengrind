/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0;
    // [AND value, subarrays ending here with that AND], nearest start first.
    let runs = [];
    for (const x of nums) {
        const updated = [[x, 1]];
        for (const [value, count] of runs) {
            const joined = value & x;
            const last = updated[updated.length - 1];
            if (last[0] === joined) last[1] += count;
            else updated.push([joined, count]);
        }
        runs = updated;
        for (const [value, count] of runs) {
            if (value === k) total += count;
        }
    }
    return total;
}
