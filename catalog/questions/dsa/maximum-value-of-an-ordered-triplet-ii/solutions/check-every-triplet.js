/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumTripletValue(nums) {
    let best = 0;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const value = (nums[i] - nums[j]) * nums[k];
                best = Math.max(best, value);
            }
        }
    }
    return best;
}
