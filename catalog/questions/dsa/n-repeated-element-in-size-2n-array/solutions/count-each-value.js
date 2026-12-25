/**
 * @param {number[]} nums
 * @return {number}
 */
function repeatedNTimes(nums) {
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        let count = 0; // reads the whole array
        for (const y of nums) {
            if (y === x) count++;
        }
        if (count > 1) return x;
    }
    return -1;
}
