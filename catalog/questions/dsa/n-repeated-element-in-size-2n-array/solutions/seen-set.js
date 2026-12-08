/**
 * @param {number[]} nums
 * @return {number}
 */
function repeatedNTimes(nums) {
    const seen = new Set();
    for (const x of nums) {
        if (seen.has(x)) return x;
        seen.add(x);
    }
    return -1;
}
