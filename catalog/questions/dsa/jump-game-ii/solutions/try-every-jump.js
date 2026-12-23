/**
 * @param {number[]} nums
 * @return {number}
 */
function jump(nums) {
    const n = nums.length;
    // n stands for "not reached yet": no real count of jumps is that large.
    const fewest = new Array(n).fill(n);
    fewest[0] = 0;
    for (let j = 1; j < n; j++) {
        for (let i = 0; i < j; i++) {
            const far = i + nums[i];  // where the longest jump from cell i lands
            if (far >= j) {
                const count = fewest[i] + 1;
                fewest[j] = Math.min(fewest[j], count);
            }
        }
    }
    return fewest[n - 1];
}
