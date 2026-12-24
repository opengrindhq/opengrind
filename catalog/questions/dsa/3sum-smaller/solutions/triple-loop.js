/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countTriplets(nums, target) {
    const n = nums.length;
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const tripleSum = nums[i] + nums[j] + nums[k];
                if (tripleSum < target) {
                    count++;
                }
            }
        }
    }
    return count;
}
