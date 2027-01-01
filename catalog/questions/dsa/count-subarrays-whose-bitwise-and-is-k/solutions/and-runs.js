/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0;
    // [AND value, how many subarrays ending here give it], nearest start first.
    let runs = [];
    for (const x of nums) {
        const joined = [[x, 1]];
        for (const [value, count] of runs) joined.push([value & x, count]);

        const merged = [];
        let found = 0;
        for (const [value, count] of joined) {
            const last = merged[merged.length - 1];
            if (last && last[0] === value) last[1] += count;
            else merged.push([value, count]);
            if (value === k) found += count;
        }
        runs = merged;
        total += found;
    }
    return total;
}
