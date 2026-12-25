/**
 * @param {number[]} nums
 * @return {number}
 */
function repeatedNTimes(nums) {
    const seen = new Set(); // every value passed so far
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        if (seen.has(x)) return x;
        seen.add(x);
    }
    return -1;
}
